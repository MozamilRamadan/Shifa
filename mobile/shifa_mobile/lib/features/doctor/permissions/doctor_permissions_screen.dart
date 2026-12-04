
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_permissions_providers.dart';

class DoctorPermissionsScreen extends ConsumerStatefulWidget {
  const DoctorPermissionsScreen({super.key});

  @override
  ConsumerState<DoctorPermissionsScreen> createState() =>
      _DoctorPermissionsScreenState();
}

class _DoctorPermissionsScreenState
    extends ConsumerState<DoctorPermissionsScreen> {
  final _formKey = GlobalKey<FormState>();
  final _patientIdController = TextEditingController();
  final _reasonController = TextEditingController();

  bool _loading = false;

  @override
  void dispose() {
    _patientIdController.dispose();
    _reasonController.dispose();
    super.dispose();
  }

  Future<void> _sendRequest() async {
    if (!_formKey.currentState!.validate()) return;

    final l10n = AppLocalizations.of(context)!;

    setState(() => _loading = true);

    try {
      await ref.read(doctorPermissionsRepositoryProvider).createRequest(
            patientId: int.parse(_patientIdController.text.trim()),
            reason: _reasonController.text.trim(),
          );

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(l10n.permissionRequestSent)),
      );

      _patientIdController.clear();
      _reasonController.clear();
    } catch (e, stackTrace) {
      debugPrint('Send permission request error: $e');
      debugPrintStack(stackTrace: stackTrace);

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text(
            l10n.failedToSendPermissionRequest(e.toString()),
          ),
        ),
      );
    } finally {
      if (mounted) {
        setState(() => _loading = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.doctorPermissionsTitle),
      ),
      body: Padding(
        padding: const EdgeInsets.all(16),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              TextFormField(
                controller: _patientIdController,
                keyboardType: TextInputType.number,
                decoration: InputDecoration(
                  labelText: l10n.patientId,
                  hintText: l10n.enterPatientId,
                  border: const OutlineInputBorder(),
                ),
                validator: (value) {
                  if (value == null || value.trim().isEmpty) {
                    return l10n.patientIdRequired;
                  }

                  final id = int.tryParse(value.trim());

                  if (id == null || id <= 0) {
                    return l10n.validPatientId;
                  }

                  return null;
                },
              ),
              const SizedBox(height: 16),
              TextFormField(
                controller: _reasonController,
                maxLines: 3,
                decoration: InputDecoration(
                  labelText: l10n.reasonOptional,
                  border: const OutlineInputBorder(),
                  alignLabelWithHint: true,
                ),
              ),
              const SizedBox(height: 24),
              ElevatedButton(
                onPressed: _loading ? null : _sendRequest,
                child: _loading
                    ? const SizedBox(
                        height: 20,
                        width: 20,
                        child: CircularProgressIndicator(
                          strokeWidth: 2,
                        ),
                      )
                    : Text(l10n.sendRequest),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
