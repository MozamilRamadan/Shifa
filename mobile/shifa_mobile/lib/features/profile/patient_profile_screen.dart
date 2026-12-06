
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../l10n/app_localizations.dart';
import '../../../core/errors/api_error_handler.dart';
import '../auth/presentation/auth_controller.dart';
import 'data/profile_providers.dart';

class PatientProfileScreen extends ConsumerStatefulWidget {
  const PatientProfileScreen({super.key});

  @override
  ConsumerState<PatientProfileScreen> createState() =>
      _PatientProfileScreenState();
}

class _PatientProfileScreenState extends ConsumerState<PatientProfileScreen> {
  final _formKey = GlobalKey<FormState>();
  final _firstNameController = TextEditingController();
  final _lastNameController = TextEditingController();

  int? _patientId;
  bool _loading = false;
  bool _initialized = false;

  @override
  void initState() {
    super.initState();
    _loadProfile();
  }

  @override
  void dispose() {
    _firstNameController.dispose();
    _lastNameController.dispose();
    super.dispose();
  }

  Future<void> _loadProfile() async {
    setState(() => _loading = true);

    try {
      final profile = await ref
          .read(profileRepositoryProvider)
          .getMyPatientProfile();

      final patientId = int.tryParse(profile['patientId'].toString());

      if (!mounted) return;

      _patientId = patientId;
      _firstNameController.text = profile['firstName']?.toString() ?? '';
      _lastNameController.text = profile['lastName']?.toString() ?? '';

      setState(() => _initialized = true);
    } catch (e, stackTrace) {
      debugPrint('LOAD PROFILE ERROR: $e');
      debugPrint('STACK TRACE: $stackTrace');

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(ApiErrorHandler.getMessage(e)),
          duration: const Duration(seconds: 8),
        ),
      );
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _saveProfile() async {
    if (!_formKey.currentState!.validate()) return;

    setState(() => _loading = true);

    try {
      await ref.read(profileRepositoryProvider).updateMyProfile(
            firstName: _firstNameController.text.trim(),
            lastName: _lastNameController.text.trim(),
          );

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(AppLocalizations.of(context)!.profileUpdated),
        ),
      );
    } catch (e, stackTrace) {
      debugPrint('UPDATE PROFILE ERROR: $e');
      debugPrint('STACK TRACE: $stackTrace');

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(ApiErrorHandler.getMessage(e)),
          duration: const Duration(seconds: 8),
        ),
      );
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Future<void> _logout() async {
    try {
      await ref.read(authControllerProvider.notifier).logout();
    } catch (_) {}

    if (mounted) context.go('/login');
  }

  void _openDoctorApplication() {
    context.push('/patient-become-doctor');
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.profile),
        actions: [
          IconButton(
            tooltip: l10n.logout,
            icon: const Icon(Icons.logout),
            onPressed: _logout,
          ),
        ],
      ),
      body: _loading && !_initialized
          ? const Center(child: CircularProgressIndicator())
          : !_initialized
              ? Center(
                  child: ElevatedButton(
                    onPressed: _loadProfile,
                    child: Text(l10n.retry),
                  ),
                )
              : SingleChildScrollView(
                  padding: const EdgeInsets.all(20),
                  child: Form(
                    key: _formKey,
                    child: Column(
                      children: [
                        const CircleAvatar(
                          radius: 45,
                          child: Icon(Icons.person, size: 45),
                        ),

                        if (_patientId != null) ...[
                          const SizedBox(height: 16),
                          ListTile(
                            leading: const Icon(Icons.badge_outlined),
                            title: Text(l10n.patientIdLabel),
                            subtitle: SelectableText(_patientId.toString()),
                          ),
                        ],

                        const SizedBox(height: 24),

                        TextFormField(
                          controller: _firstNameController,
                          decoration: InputDecoration(
                            labelText: l10n.firstName,
                            border: const OutlineInputBorder(),
                          ),
                          validator: (value) =>
                              value == null || value.trim().isEmpty
                                  ? l10n.firstNameRequired
                                  : null,
                        ),

                        const SizedBox(height: 16),

                        TextFormField(
                          controller: _lastNameController,
                          decoration: InputDecoration(
                            labelText: l10n.lastName,
                            border: const OutlineInputBorder(),
                          ),
                          validator: (value) =>
                              value == null || value.trim().isEmpty
                                  ? l10n.lastNameRequired
                                  : null,
                        ),

                        const SizedBox(height: 24),

                        SizedBox(
                          width: double.infinity,
                          child: ElevatedButton(
                            onPressed: _loading ? null : _saveProfile,
                            child: _loading
                                ? const SizedBox(
                                    width: 20,
                                    height: 20,
                                    child: CircularProgressIndicator(
                                      strokeWidth: 2,
                                    ),
                                  )
                                : Text(l10n.saveChanges),
                          ),
                        ),

                        const SizedBox(height: 16),

                        ListTile(
                          leading: const Icon(Icons.lock_outline),
                          title: Text(l10n.changePassword),
                          trailing: const Icon(Icons.arrow_forward_ios),
                          onTap: () => context.push('/change-password'),
                        ),

                        const Divider(height: 24),

                        ListTile(
                          leading: const Icon(
                            Icons.medical_services_outlined,
                          ),
                          title: Text(l10n.becomeDoctor),
                          subtitle: Text(l10n.becomeDoctorSubtitle),
                          trailing: const Icon(Icons.arrow_forward_ios),
                          onTap: _openDoctorApplication,
                        ),
                      ],
                    ),
                  ),
                ),
    );
  }
}
