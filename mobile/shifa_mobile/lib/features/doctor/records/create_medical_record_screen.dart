import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_records_providers.dart';
import 'data/models/create_medical_record_request.dart';

class CreateMedicalRecordScreen extends ConsumerStatefulWidget {
  final int patientId;

  const CreateMedicalRecordScreen({
    super.key,
    required this.patientId,
  });

  @override
  ConsumerState<CreateMedicalRecordScreen> createState() =>
      _CreateMedicalRecordScreenState();
}

class _CreateMedicalRecordScreenState
    extends ConsumerState<CreateMedicalRecordScreen> {
  final _formKey = GlobalKey<FormState>();
  final _titleController = TextEditingController();
  final _diagnosisController = TextEditingController();
  final _descriptionController = TextEditingController();
  final _treatmentController = TextEditingController();
  final _prescriptionController = TextEditingController();

  bool _isSubmitting = false;

  @override
  void dispose() {
    _titleController.dispose();
    _diagnosisController.dispose();
    _descriptionController.dispose();
    _treatmentController.dispose();
    _prescriptionController.dispose();
    super.dispose();
  }

  Future<void> _submit(AppLocalizations l10n) async {
    if (!_formKey.currentState!.validate()) return;

    setState(() => _isSubmitting = true);

    try {
      final request = CreateMedicalRecordRequest(
        patientId: widget.patientId,
        title: _titleController.text.trim(),
        diagnosis: _diagnosisController.text.trim(),
        description: _descriptionController.text.trim().isEmpty
            ? null
            : _descriptionController.text.trim(),
        treatment: _treatmentController.text.trim().isEmpty
            ? null
            : _treatmentController.text.trim(),
        prescription: _prescriptionController.text.trim().isEmpty
            ? null
            : _prescriptionController.text.trim(),
      );

      await ref.read(createMedicalRecordProvider)(request);

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(l10n.recordCreatedSuccessfully)),
      );

      Navigator.pop(context, true);
    } catch (_) {
      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(l10n.failedToCreateRecord)),
      );
    } finally {
      if (mounted) {
        setState(() => _isSubmitting = false);
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.createMedicalRecord),
      ),
      body: Form(
        key: _formKey,
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            _buildField(
              controller: _titleController,
              label: l10n.recordTitle,
              required: true,
              errorMessage: l10n.titleRequired,
            ),
            _buildField(
              controller: _diagnosisController,
              label: l10n.diagnosis,
              required: true,
              errorMessage: l10n.diagnosisRequired,
              maxLines: 3,
            ),
            _buildField(
              controller: _descriptionController,
              label: l10n.description,
              maxLines: 3,
            ),
            _buildField(
              controller: _treatmentController,
              label: l10n.treatment,
              maxLines: 3,
            ),
            _buildField(
              controller: _prescriptionController,
              label: l10n.prescription,
              maxLines: 3,
            ),
            const SizedBox(height: 24),
            ElevatedButton(
              onPressed: _isSubmitting ? null : () => _submit(l10n),
              child: _isSubmitting
                  ? const SizedBox(
                      width: 20,
                      height: 20,
                      child: CircularProgressIndicator(strokeWidth: 2),
                    )
                  : Text(l10n.createRecord),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildField({
    required TextEditingController controller,
    required String label,
    bool required = false,
    String? errorMessage,
    int maxLines = 1,
  }) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: TextFormField(
        controller: controller,
        maxLines: maxLines,
        decoration: InputDecoration(
          labelText: label,
          border: const OutlineInputBorder(),
        ),
        validator: required
            ? (value) {
                if (value == null || value.trim().isEmpty) {
                  return errorMessage;
                }
                return null;
              }
            : null,
      ),
    );
  }
}