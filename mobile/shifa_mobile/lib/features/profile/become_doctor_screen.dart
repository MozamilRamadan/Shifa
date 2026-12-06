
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

  bool _isLoading = false;
  bool _isSubmitted = false;

  @override
  void dispose() {
    _specializationController.dispose();
    _licenseController.dispose();
    _qualificationController.dispose();
    _experienceController.dispose();
    _clinicAddressController.dispose();
    super.dispose();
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

    setState(() => _isLoading = true);

    try {
      await ref.read(profileRepositoryProvider).createDoctorProfile(
            specialization: _specializationController.text.trim(),
            licenseNumber: _licenseController.text.trim(),
            qualification: _qualificationController.text.trim(),
            yearsOfExperience:
                int.tryParse(_experienceController.text.trim()) ?? 0,
            clinicAddress: _clinicAddressController.text.trim(),
          );

      if (!mounted) return;

      setState(() {
        _isLoading = false;
        _isSubmitted = true;
      });
    } on DioException catch (e) {
      if (!mounted) return;

      setState(() => _isLoading = false);

      final statusCode = e.response?.statusCode;

      final message = switch (statusCode) {
        400 => l10n.applicationInvalidData,
        401 || 403 => l10n.applicationUnauthorized,
        409 => l10n.applicationAlreadyExists,
        _ => l10n.applicationFailed,
      };

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(message)),
      );
    } catch (_) {
      if (!mounted) return;

      setState(() => _isLoading = false);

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

  Widget _buildSuccessView(AppLocalizations l10n) {
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            const Icon(
              Icons.check_circle_outline,
              color: Colors.green,
              size: 90,
            ),
            const SizedBox(height: 20),
            Text(
              l10n.applicationSubmitted,
              style: Theme.of(context).textTheme.headlineSmall,
              textAlign: TextAlign.center,
            ),
            const SizedBox(height: 12),
            Text(
              l10n.applicationSubmittedMessage,
              textAlign: TextAlign.center,
              style: Theme.of(context).textTheme.bodyLarge,
            ),
            const SizedBox(height: 28),
            SizedBox(
              width: double.infinity,
              child: FilledButton(
                onPressed: () => Navigator.of(context).pop(),
                child: Text(l10n.backToProfile),
              ),
            ),
          ],
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.doctorApplication),
      ),
      body: _isSubmitted
          ? _buildSuccessView(l10n)
          : SafeArea(
              child: Form(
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
                        color: Theme.of(context)
                            .colorScheme
                            .surfaceContainerHighest,
                        borderRadius: BorderRadius.circular(12),
                      ),
                      child: Row(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          const Icon(Icons.info_outline),
                          const SizedBox(width: 10),
                          Expanded(
                            child: Text(l10n.applicationNote),
                          ),
                        ],
                      ),
                    ),

                    const SizedBox(height: 24),

                    SizedBox(
                      height: 52,
                      child: FilledButton(
                        onPressed:
                            _isLoading ? null : _submitApplication,
                        child: _isLoading
                            ? const SizedBox(
                                height: 22,
                                width: 22,
                                child: CircularProgressIndicator(
                                  strokeWidth: 2,
                                ),
                              )
                            : Text(l10n.submitApplication),
                      ),
                    ),
                  ],
                ),
              ),
            ),
    );
  }
}
