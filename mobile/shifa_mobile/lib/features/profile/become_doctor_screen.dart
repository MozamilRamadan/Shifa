
import 'package:dio/dio.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/profile_providers.dart';

class BecomeDoctorScreen extends ConsumerStatefulWidget {
  const BecomeDoctorScreen({super.key});

  @override
  ConsumerState<BecomeDoctorScreen> createState() =>
      _BecomeDoctorScreenState();
}

class _BecomeDoctorScreenState extends ConsumerState<BecomeDoctorScreen> {
  final _formKey = GlobalKey<FormState>();

  final _specializationController = TextEditingController();
  final _licenseController = TextEditingController();
  final _qualificationController = TextEditingController();
  final _experienceController = TextEditingController();
  final _clinicAddressController = TextEditingController();

  bool _isLoading = true;
  bool _isSubmitting = false;
  bool _hasApplication = false;
  String? _loadError;
  Map<String, dynamic>? _doctorProfile;

  @override
  void initState() {
    super.initState();
    _loadDoctorApplication();
  }

  @override
  void dispose() {
    _specializationController.dispose();
    _licenseController.dispose();
    _qualificationController.dispose();
    _experienceController.dispose();
    _clinicAddressController.dispose();
    super.dispose();
  }

  Future<void> _loadDoctorApplication() async {
    setState(() {
      _isLoading = true;
      _loadError = null;
    });

    try {
      final profile = await ref
          .read(profileRepositoryProvider)
          .getMyDoctorProfile();

      if (!mounted) return;

      setState(() {
        _doctorProfile = profile;
        _hasApplication = true;
        _isLoading = false;
      });
    } on DioException catch (e) {
      if (!mounted) return;

      if (e.response?.statusCode == 404) {
        setState(() {
          _doctorProfile = null;
          _hasApplication = false;
          _isLoading = false;
        });
        return;
      }

      setState(() {
        _loadError = AppLocalizations.of(context)!.applicationStatusLoadFailed;
        _isLoading = false;
      });
    } catch (_) {
      if (!mounted) return;

      setState(() {
        _loadError = AppLocalizations.of(context)!.applicationStatusLoadFailed;
        _isLoading = false;
      });
    }
  }

  String? _validateSpecialization(String? value, AppLocalizations l10n) {
    if (value == null || value.trim().isEmpty) {
      return l10n.specializationRequired;
    }
    if (value.trim().length < 2) {
      return l10n.minimumTwoCharacters;
    }
    if (value.trim().length > 150) {
      return l10n.applicationInvalidData;
    }
    return null;
  }

  String? _validateLicense(String? value, AppLocalizations l10n) {
    if (value == null || value.trim().isEmpty) {
      return l10n.licenseNumberRequired;
    }
    if (value.trim().length < 3) {
      return l10n.minimumThreeCharacters;
    }
    if (value.trim().length > 100) {
      return l10n.applicationInvalidData;
    }
    return null;
  }

  String? _validateExperience(String? value, AppLocalizations l10n) {
    if (value == null || value.trim().isEmpty) return null;

    final experience = int.tryParse(value.trim());

    if (experience == null || experience < 0 || experience > 70) {
      return l10n.invalidExperience;
    }

    return null;
  }

  Future<void> _submitApplication() async {
    final l10n = AppLocalizations.of(context)!;

    if (!_formKey.currentState!.validate()) return;

    setState(() => _isSubmitting = true);

    try {
      final response = await ref
          .read(profileRepositoryProvider)
          .createDoctorProfile(
            specialization: _specializationController.text.trim(),
            licenseNumber: _licenseController.text.trim(),
            qualification: _qualificationController.text.trim(),
            yearsOfExperience:
                int.tryParse(_experienceController.text.trim()),
            clinicAddress: _clinicAddressController.text.trim(),
          );

      if (!mounted) return;

      // Prefer the response from creation, then refresh from Doctors/me.
      Map<String, dynamic> profile = response;

      try {
        profile = await ref
            .read(profileRepositoryProvider)
            .getMyDoctorProfile();
      } catch (_) {
        // Keep the successful creation response if refreshing fails.
      }

      if (!mounted) return;

      setState(() {
        _doctorProfile = profile;
        _hasApplication = true;
        _isSubmitting = false;
      });
    } on DioException catch (e) {
      if (!mounted) return;

      setState(() => _isSubmitting = false);

      final message = switch (e.response?.statusCode) {
        400 => l10n.applicationInvalidData,
        401 || 403 => l10n.applicationUnauthorized,
        409 => l10n.applicationAlreadyExists,
        _ => l10n.applicationFailed,
      };

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(message)),
      );

      // A 409 may mean an application already exists.
      if (e.response?.statusCode == 409) {
        await _loadDoctorApplication();
      }
    } catch (_) {
      if (!mounted) return;

      setState(() => _isSubmitting = false);

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(l10n.applicationFailed)),
      );
    }
  }

  Widget _buildTextField({
    required String label,
    required String hint,
    required TextEditingController controller,
    String? Function(String?, AppLocalizations)? validator,
    TextInputType keyboardType = TextInputType.text,
    int maxLines = 1,
    int? maxLength,
  }) {
    final l10n = AppLocalizations.of(context)!;

    return Padding(
      padding: const EdgeInsets.only(bottom: 18),
      child: TextFormField(
        controller: controller,
        keyboardType: keyboardType,
        maxLines: maxLines,
        maxLength: maxLength,
        decoration: InputDecoration(
          labelText: label,
          hintText: hint,
          border: OutlineInputBorder(
            borderRadius: BorderRadius.circular(12),
          ),
          alignLabelWithHint: maxLines > 1,
        ),
        validator: validator == null
            ? null
            : (value) => validator(value, l10n),
      ),
    );
  }

  Widget _buildApplicationStatus(AppLocalizations l10n) {
    final status = int.tryParse(
      _doctorProfile?['applicationStatus']?.toString() ?? '',
    );

    final String statusText;
    final String description;
    final IconData statusIcon;
    final Color statusColor;

    switch (status) {
      case 1:
        statusText = l10n.doctorApplicationPending;
        description = l10n.doctorApplicationPendingDescription;
        statusIcon = Icons.hourglass_top_rounded;
        statusColor = Colors.orange;
        break;
      case 2:
        statusText = l10n.doctorApplicationApproved;
        description = l10n.doctorApplicationApprovedDescription;
        statusIcon = Icons.check_circle_outline_rounded;
        statusColor = Colors.green;
        break;
      case 3:
        statusText = l10n.doctorApplicationRejected;
        description = l10n.doctorApplicationRejectedDescription;
        statusIcon = Icons.cancel_outlined;
        statusColor = Colors.red;
        break;
      default:
        statusText = l10n.doctorApplicationUnknown;
        description = l10n.doctorApplicationUnknownDescription;
        statusIcon = Icons.help_outline_rounded;
        statusColor = Colors.grey;
    }

    final profile = _doctorProfile ?? {};

    return ListView(
      padding: const EdgeInsets.all(20),
      children: [
        const SizedBox(height: 12),
        Icon(statusIcon, size: 76, color: statusColor),
        const SizedBox(height: 18),
        Text(
          l10n.doctorApplicationStatus,
          textAlign: TextAlign.center,
          style: Theme.of(context).textTheme.titleLarge,
        ),
        const SizedBox(height: 12),
        Container(
          padding: const EdgeInsets.all(16),
          decoration: BoxDecoration(
            color: statusColor.withValues(alpha: 0.10),
            borderRadius: BorderRadius.circular(14),
            border: Border.all(
              color: statusColor.withValues(alpha: 0.35),
            ),
          ),
          child: Column(
            children: [
              Text(
                statusText,
                textAlign: TextAlign.center,
                style: Theme.of(context).textTheme.titleMedium?.copyWith(
                      color: statusColor,
                      fontWeight: FontWeight.bold,
                    ),
              ),
              const SizedBox(height: 8),
              Text(
                description,
                textAlign: TextAlign.center,
              ),
            ],
          ),
        ),
        const SizedBox(height: 28),
        Text(
          l10n.doctorApplicationDetails,
          style: Theme.of(context).textTheme.titleMedium,
        ),
        const SizedBox(height: 12),
        _buildDetailTile(
          icon: Icons.medical_services_outlined,
          title: l10n.specialization,
          value: profile['specialization']?.toString(),
        ),
        _buildDetailTile(
          icon: Icons.badge_outlined,
          title: l10n.licenseNumber,
          value: profile['licenseNumber']?.toString(),
        ),
        _buildDetailTile(
          icon: Icons.school_outlined,
          title: l10n.qualification,
          value: profile['qualification']?.toString(),
        ),
        _buildDetailTile(
          icon: Icons.work_outline,
          title: l10n.yearsOfExperience,
          value: profile['yearsOfExperience']?.toString(),
        ),
        _buildDetailTile(
          icon: Icons.location_on_outlined,
          title: l10n.clinicAddress,
          value: profile['clinicAddress']?.toString(),
        ),
        const SizedBox(height: 20),
        OutlinedButton.icon(
          onPressed: _loadDoctorApplication,
          icon: const Icon(Icons.refresh),
          label: Text(l10n.refreshApplicationStatus),
        ),
        const SizedBox(height: 12),
        TextButton(
          onPressed: () => Navigator.of(context).pop(),
          child: Text(l10n.backToProfile),
        ),
      ],
    );
  }

  Widget _buildDetailTile({
    required IconData icon,
    required String title,
    String? value,
  }) {
    if (value == null || value.trim().isEmpty) return const SizedBox.shrink();

    return ListTile(
      contentPadding: EdgeInsets.zero,
      leading: Icon(icon),
      title: Text(title),
      subtitle: Text(value),
    );
  }

  Widget _buildApplicationForm(AppLocalizations l10n) {
    return Form(
      key: _formKey,
      child: ListView(
        padding: const EdgeInsets.all(20),
        children: [
          Text(
            l10n.doctorApplicationDescription,
            style: Theme.of(context).textTheme.bodyLarge,
          ),
          const SizedBox(height: 24),
          _buildTextField(
            label: l10n.specialization,
            hint: l10n.specializationHint,
            controller: _specializationController,
            validator: _validateSpecialization,
            maxLength: 150,
          ),
          _buildTextField(
            label: l10n.licenseNumber,
            hint: l10n.licenseNumberHint,
            controller: _licenseController,
            validator: _validateLicense,
            maxLength: 100,
          ),
          _buildTextField(
            label: l10n.qualification,
            hint: l10n.qualificationHint,
            controller: _qualificationController,
            maxLength: 200,
          ),
          _buildTextField(
            label: l10n.yearsOfExperience,
            hint: l10n.yearsOfExperienceHint,
            controller: _experienceController,
            keyboardType: TextInputType.number,
            validator: _validateExperience,
          ),
          _buildTextField(
            label: l10n.clinicAddress,
            hint: l10n.clinicAddressHint,
            controller: _clinicAddressController,
            maxLines: 2,
            maxLength: 500,
          ),
          Container(
            padding: const EdgeInsets.all(14),
            decoration: BoxDecoration(
              color: Theme.of(context).colorScheme.surfaceContainerHighest,
              borderRadius: BorderRadius.circular(12),
            ),
            child: Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                const Icon(Icons.info_outline),
                const SizedBox(width: 10),
                Expanded(child: Text(l10n.applicationNote)),
              ],
            ),
          ),
          const SizedBox(height: 24),
          SizedBox(
            height: 52,
            child: FilledButton(
              onPressed: _isSubmitting ? null : _submitApplication,
              child: _isSubmitting
                  ? const SizedBox(
                      height: 22,
                      width: 22,
                      child: CircularProgressIndicator(strokeWidth: 2),
                    )
                  : Text(l10n.submitApplication),
            ),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    Widget body;

    if (_isLoading) {
      body = const Center(child: CircularProgressIndicator());
    } else if (_loadError != null) {
      body = Center(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Icon(Icons.error_outline, size: 48),
              const SizedBox(height: 12),
              Text(
                _loadError!,
                textAlign: TextAlign.center,
              ),
              const SizedBox(height: 16),
              FilledButton.icon(
                onPressed: _loadDoctorApplication,
                icon: const Icon(Icons.refresh),
                label: Text(l10n.retry),
              ),
            ],
          ),
        ),
      );
    } else if (_hasApplication) {
      body = _buildApplicationStatus(l10n);
    } else {
      body = _buildApplicationForm(l10n);
    }

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.doctorApplication),
      ),
      body: SafeArea(child: body),
    );
  }
}
