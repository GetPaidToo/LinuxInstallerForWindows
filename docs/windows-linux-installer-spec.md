# Windows Linux Installer (WLI) - Product Specification (Windows 10)

## 1) Vision and scope
WLI is a Windows 10 desktop application that guides non-technical users through safe Linux installation with dual-boot defaults.

**Primary goal:** install a curated Linux distribution with minimal risk and minimal user effort.

**Out of scope for v1:** replacing Windows, unattended enterprise imaging, and non-x86 hardware support.

---

## 2) Target users
- **Beginner mode users:** want “one-click” defaults and safety prompts.
- **Advanced mode users:** want manual partition sizes, filesystem, and bootloader behavior.

---

## 3) Platform and architecture
- **Client OS:** Windows 10 (22H2 and recent builds), x64.
- **Application stack:** WPF (.NET 8), MVVM pattern.
- **Privilege model:**
  - Standard user for browsing/configuration.
  - Elevated privilege only for disk operations, boot setup, and USB writing.
- **Execution model:** orchestrated step engine with resume support.

### Core components
1. **Catalog Service**
   - Fetches signed distro catalog JSON from app server/CDN.
   - Contains distro metadata, versions, ISO URLs, checksums, release notes links.
2. **Download Manager**
   - HTTPS download with pause/resume and retry.
   - SHA-256/SHA-512 verification.
3. **System Inspector**
   - Detects UEFI/BIOS, GPT/MBR, BitLocker, secure boot, free space, disks.
4. **Partition Planner**
   - Computes safe shrink options and partition plans.
5. **Install Media Builder**
   - Creates bootable USB (Rufus-like pipeline using validated write logic).
   - Optional direct-install workflow if Windows-side installer is supported by distro.
6. **Boot Configuration Manager**
   - Preserves Windows bootloader and configures dual-boot chain.
7. **Installer Orchestrator**
   - Runs validated stages with checkpoints, rollback prompts, and logging.
8. **Telemetry + Log Service**
   - Local logs by default; opt-in diagnostics export.

---

## 4) Functional requirements

### 4.1 Distro selection
- Provide curated list: Ubuntu, Fedora, Debian, Linux Mint (Ubuntu-based), Manjaro (Arch-based), Pop!_OS.
- Show per distro:
  - Current stable version + LTS flag.
  - ISO size, architecture, desktop flavor.
  - Official source and release notes.
- Allow “Recommended” filter for beginner-safe options.

### 4.2 Official ISO download
- Download only from whitelisted official domains in catalog.
- Display progress, speed, ETA, and remaining bytes.
- Verify checksum before enabling next step.
- Block workflow if checksum mismatch.

### 4.3 Partitioning guidance
- Disk health and readiness checks before any write.
- **Automatic mode:**
  - Shrink Windows partition safely.
  - Create EFI (if needed), root (`/`), swap, home (`/home`) according to presets.
- **Manual mode (advanced):**
  - User-defined sizes and filesystems (ext4, btrfs, xfs where supported by distro profile).
- Preserve Windows partition and bootloader by default.
- Require explicit confirmation (typed confirmation) before destructive operations.

### 4.4 Bootable environment
- USB creation flow:
  - Device selection with irreversible-action warning.
  - Fast/full format options.
  - Write verification pass.
- Direct install option:
  - Enabled only for distro profiles that support unattended/assisted install from Windows safely.

### 4.5 UX and guidance
- Wizard-based UI with concise language and plain-English warnings.
- “Why this matters” tooltips for EFI, swap, secure boot, and encryption choices.
- Visible stepper and stage-by-stage progress.
- Recoverable failures with “Retry”, “Back”, and “Export logs”.

### 4.6 Safety checks
- Minimum free space threshold checks.
- BitLocker status check and required actions (suspend/backup recovery key).
- Hibernation/fast startup check and remediation guide.
- SMART warning display if disk health is degraded.
- Power-state warning for laptops under low battery.

### 4.7 Logging and troubleshooting
- Structured logs (JSON lines + human-readable timeline).
- Redaction of personal paths/account identifiers in exported logs.
- Include stage IDs, command outputs, error codes, and remediation hints.

---

## 5) Optional advanced features
1. Full-disk or partition-level encryption presets (LUKS with strong defaults).
2. One-click install profile (recommended distro + auto partition + dual-boot).
3. Automatic EFI/BIOS detection and bootloader recipe selection.
4. Snapshot of installation plan as a shareable JSON manifest.

---

## 6) GUI flow (wizard)

## Step 0 - Welcome
- “Install Linux alongside Windows safely.”
- Buttons: **Get Started**, **Advanced Mode** toggle.

## Step 1 - System readiness scan
- Detects: firmware mode, disks, BitLocker, free space, secure boot.
- Shows blocking issues with one-click remediation links.

## Step 2 - Choose Linux distribution
- Card layout with distro logos, version, support window.
- “Best for beginners” badges.

## Step 3 - Download & verify ISO
- Shows source URL domain, progress, checksum status.
- Download retry and mirror fallback (official mirrors only).

## Step 4 - Installation method
- Options:
  1. **Create bootable USB** (recommended)
  2. **Direct install** (if supported)

## Step 5 - Partition plan
- **Default plan:** auto shrink + create root/swap/home.
- **Advanced plan:** custom partitions/filesystems; live preview of resulting layout.
- Risk banner if user selects non-default/destructive actions.

## Step 6 - Bootloader & firmware
- Dual-boot default: keep Windows Boot Manager and register Linux entry.
- Optional alternatives in advanced mode.

## Step 7 - Review and confirm
- Summary checklist:
  - Target disk
  - New partition table changes
  - Distro/version
  - Install method
- Requires checkbox + typed confirmation phrase.

## Step 8 - Execute
- Stage progress:
  1. Prepare
  2. Partition
  3. Write/install
  4. Configure boot
  5. Validate
- On error: guided rollback/retry options.

## Step 9 - Finish
- Success screen with reboot instructions and first-boot tips.
- “Export log bundle” action.

---

## 7) Backend automation logic (state machine)

`DraftPlan -> ValidatePlan -> AcquireISO -> VerifyISO -> PrepareTarget -> Partition -> Deploy -> ConfigureBoot -> PostChecks -> Completed`

### Stage details
- **ValidatePlan:** ensures constraints (space, firmware compatibility, boot mode consistency).
- **AcquireISO/VerifyISO:** strict TLS and checksum validation.
- **PrepareTarget:** USB lock/unmount, partition lock checks.
- **Partition:** transaction-like execution; pre/post snapshots where possible.
- **Deploy:** writes ISO or invokes installer payload.
- **ConfigureBoot:** uses UEFI entry creation and preserves Windows first/available fallback.
- **PostChecks:** confirms boot entries, partition UUID mapping, and generated fstab/boot config sanity.

---

## 8) Safeguards and anti-data-loss design
1. **Hard preflight gates:** cannot proceed with unresolved blockers.
2. **Dry-run preview:** every partition action previewed with before/after map.
3. **Device identity verification:** show disk serial/model and require explicit selection.
4. **Destructive action interlock:** typed phrase + countdown + final confirmation.
5. **Rollback strategy:** for each stage define compensating action where possible.
6. **Immutable audit trail:** append-only operation log with timestamps.
7. **Known risky configurations blocked by default:** dynamic disks, unsupported RAID modes, heavily fragmented/no-shrink scenarios.

---

## 9) Security model
- Signed catalog and signed app updates.
- Certificate pinning (or key pinning) for catalog endpoint.
- Run privileged operations in isolated helper process.
- Verify binaries/scripts integrity before execution.
- No plaintext storage of secrets (encryption passphrase handled in-memory only).

---

## 10) Data model (prototype)

### Distro catalog entry
```json
{
  "id": "ubuntu",
  "name": "Ubuntu",
  "channel": "LTS",
  "version": "24.04.2",
  "isoUrl": "https://releases.ubuntu.com/...iso",
  "sha256": "<hash>",
  "officialDomains": ["releases.ubuntu.com"],
  "supportsDirectInstall": false,
  "profiles": ["beginner", "advanced"]
}
```

### Install plan excerpt
```json
{
  "targetDisk": "Disk1",
  "mode": "DualBoot",
  "partitionScheme": {
    "shrinkWindowsByGB": 120,
    "rootGB": 60,
    "swapGB": 8,
    "homeGB": 52,
    "fsRoot": "ext4",
    "fsHome": "ext4"
  },
  "bootloader": {
    "strategy": "PreserveWindowsBootManager",
    "firmwareMode": "UEFI"
  }
}
```

---

## 11) Milestone implementation plan
1. **M1 (existing + hardening):** catalog + download + checksum + improved logs.
2. **M2:** system readiness inspector + wizard scaffolding.
3. **M3:** partition planner simulation and visualizer (no writes yet).
4. **M4:** USB creator and verification.
5. **M5:** privileged disk operations + dual-boot configuration.
6. **M6:** advanced mode (custom FS, encryption presets, boot options).
7. **M7:** reliability pass, fault injection tests, accessibility and localization.

---

## 12) Acceptance criteria (v1)
- User can select supported distro and download official ISO with checksum verification.
- App blocks unsafe operations and explains remediation.
- App can create bootable USB reliably with verification.
- App supports guided dual-boot partition plan with Windows preservation defaults.
- App produces actionable logs for every stage and failure path.
- End-to-end beginner workflow completes without requiring command-line usage.
