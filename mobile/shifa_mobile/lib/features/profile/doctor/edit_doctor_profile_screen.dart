

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../l10n/app_localizations.dart';
import '../../../../core/errors/api_error_handler.dart';
import '../data/profile_providers.dart';

class EditDoctorProfileScreen extends ConsumerStatefulWidget {
  final Map<String, dynamic> profile;

  const EditDoctorProfileScreen({
    super.key,
    required this.profile,
  });

  @override
  ConsumerState<EditDoctorProfileScreen> createState() =>
      _EditDoctorProfileScreenState();
}

class _EditDoctorProfileScreenState
    extends ConsumerState<EditDoctorProfileScreen> {
  final _formKey = GlobalKey<FormState>();

  late final TextEditingController _firstNameController;
  late final TextEditingController _lastNameController;
  late final TextEditingController _specializationController;
  late final TextEditingController _licenseController;
  late final TextEditingController _qualificationController;
  late final TextEditingController _experienceController;
  late final TextEditingController _clinicAddressController;

  bool _loading = false;

  ThemeData get _theme => Theme.of(context);
  ColorScheme get _scheme => _theme.colorScheme;

  @override
  void initState() {
    super.initState();

    _firstNameController = TextEditingController(
      text: widget.profile['firstName']?.toString() ?? '',
    );
    _lastNameController = TextEditingController(
      text: widget.profile['lastName']?.toString() ?? '',
    );
    _specializationController = TextEditingController(
      text: widget.profile['specialization']?.toString() ?? '',
    );
    _licenseController = TextEditingController(
      text: widget.profile['licenseNumber']?.toString() ?? '',
    );
    _qualificationController = TextEditingController(
      text: widget.profile['qualification']?.toString() ?? '',
    );
    _experienceController = TextEditingController(
      text: widget.profile['yearsOfExperience']?.toString() ?? '',
    );
    _clinicAddressController = TextEditingController(
      text: widget.profile['clinicAddress']?.toString() ?? '',
    );
  }

  @override
  void dispose() {
    _firstNameController.dispose();
    _lastNameController.dispose();
    _specializationController.dispose();
    _licenseController.dispose();
    _qualificationController.dispose();
    _experienceController.dispose();
    _clinicAddressController.dispose();
    super.dispose();
  }

  String? _requiredValidator(String? value) {
    if (value == null || value.trim().isEmpty) {
      return 'This field is required';
    }

    return null;
  }

  String? _experienceValidator(String? value) {
    if (value == null || value.trim().isEmpty) return null;

    final experience = int.tryParse(value);

    if (experience == null || experience < 0 || experience > 70) {
      return 'Enter a number between 0 and 70';
    }

    return null;
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) return;

    setState(() => _loading = true);

    try {
      final repository = ref.read(profileRepositoryProvider);

      await repository.updateMyDoctorProfile(
        specialization: _specializationController.text.trim(),
        licenseNumber: _licenseController.text.trim(),
        qualification: _qualificationController.text.trim(),
        yearsOfExperience: _experienceController.text.trim().isEmpty
            ? null
            : int.parse(_experienceController.text.trim()),
        clinicAddress: _clinicAddressController.text.trim(),
      );

      await repository.updateMyProfile(
        firstName: _firstNameController.text.trim(),
        lastName: _lastNameController.text.trim(),
      );

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(
            AppLocalizations.of(context)!.profileUpdated,
          ),
        ),
      );

      context.pop(true);
    } catch (e) {
      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(ApiErrorHandler.getMessage(e)),
        ),
      );
    } finally {
      if (mounted) {
        setState(() => _loading = false);
      }
    }
  }

  Widget _field({
    required String label,
    required TextEditingController controller,
    required IconData icon,
    String? Function(String?)? validator,
    TextInputType? keyboardType,
    List<TextInputFormatter>? inputFormatters,
    int maxLines = 1,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: TextFormField(
        controller: controller,
        validator: validator,
        keyboardType: keyboardType,
        inputFormatters: inputFormatters,
        maxLines: maxLines,
        textCapitalization: TextCapitalization.words,
        style: TextStyle(color: _scheme.onSurface),
        decoration: InputDecoration(
          labelText: label,
          prefixIcon: Icon(icon, color: _scheme.secondary),
          filled: true,
          fillColor: _theme.scaffoldBackgroundColor,
          border: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide.none,
          ),
          enabledBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide.none,
          ),
          focusedBorder: OutlineInputBorder(
            borderRadius: BorderRadius.circular(14),
            borderSide: BorderSide(
              color: _scheme.secondary,
              width: 1.5,
            ),
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      backgroundColor: _theme.scaffoldBackgroundColor,
      appBar: AppBar(
        title: const Text('Edit Doctor Profile'),
      ),
      body: SafeArea(
        child: SingleChildScrollView(
          padding: const EdgeInsets.all(20),
          child: Center(
            child: ConstrainedBox(
              constraints: const BoxConstraints(maxWidth: 600),
              child: Form(
                key: _formKey,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.stretch,
                  children: [
                    Text(
                      'Personal Information',
                      style: _theme.textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.bold,
                        color: _scheme.primary,
                      ),
                    ),
                    const SizedBox(height: 16),

                    _field(
                      label: l10n.firstName,
                      controller: _firstNameController,
                      icon: Icons.person_outline,
                      validator: _requiredValidator,
                    ),
                    _field(
                      label: l10n.lastName,
                      controller: _lastNameController,
                      icon: Icons.person_outline,
                      validator: _requiredValidator,
                    ),

                    const SizedBox(height: 12),

                    Text(
                      'Professional Information',
                      style: _theme.textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.bold,
                        color: _scheme.primary,
                      ),
                    ),
                    const SizedBox(height: 16),

                    _field(
                      label: 'Specialization',
                      controller: _specializationController,
                      icon: Icons.medical_services_outlined,
                      validator: _requiredValidator,
                    ),
                    _field(
                      label: 'License Number',
                      controller: _licenseController,
                      icon: Icons.badge_outlined,
                      validator: _requiredValidator,
                    ),
                    _field(
                      label: 'Qualification',
                      controller: _qualificationController,
                      icon: Icons.school_outlined,
                    ),
                    _field(
                      label: 'Years of Experience',
                      controller: _experienceController,
                      icon: Icons.work_history_outlined,
                      keyboardType: TextInputType.number,
                      inputFormatters: [
                        FilteringTextInputFormatter.digitsOnly,
                      ],
                      validator: _experienceValidator,
                    ),
                    _field(
                      label: 'Clinic Address',
                      controller: _clinicAddressController,
                      icon: Icons.location_on_outlined,
                      maxLines: 3,
                    ),

                    const SizedBox(height: 12),

                    SizedBox(
                      height: 50,
                      child: ElevatedButton(
                        onPressed: _loading ? null : _save,
                        style: ElevatedButton.styleFrom(
                          backgroundColor: _scheme.secondary,
                          foregroundColor: _scheme.onSecondary,
                          shape: RoundedRectangleBorder(
                            borderRadius: BorderRadius.circular(13),
                          ),
                        ),
                        child: _loading
                            ? SizedBox(
                                width: 22,
                                height: 22,
                                child: CircularProgressIndicator(
                                  strokeWidth: 2,
                                  color: _scheme.onSecondary,
                                ),
                              )
                            : Text(l10n.saveChanges),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
