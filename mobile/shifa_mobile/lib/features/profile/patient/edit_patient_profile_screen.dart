import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../../l10n/app_localizations.dart';
import '../../../../core/errors/api_error_handler.dart';
import '../data/profile_providers.dart';

class EditPatientProfileScreen extends ConsumerStatefulWidget {
  final Map<String, dynamic> profile;

  const EditPatientProfileScreen({super.key, required this.profile});

  @override
  ConsumerState<EditPatientProfileScreen> createState() =>
      _EditPatientProfileScreenState();
}

class _EditPatientProfileScreenState
    extends ConsumerState<EditPatientProfileScreen> {
  final _formKey = GlobalKey<FormState>();

  late final TextEditingController _addressController;
  late final TextEditingController _emergencyNameController;
  late final TextEditingController _emergencyPhoneController;

  DateTime? _dateOfBirth;
  String? _gender;
  String? _bloodType;
  bool _loading = false;
      
    String? _normalizeBloodType(String? value) {
  const validTypes = [
    'A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+', 'O-',
  ];

  return validTypes.contains(value) ? value : null;
}

  @override
  void initState() {
    super.initState();

    _addressController = TextEditingController(
      text: widget.profile['address']?.toString() ?? '',
    );
    _emergencyNameController = TextEditingController(
      text: widget.profile['emergencyContactName']?.toString() ?? '',
    );
    _emergencyPhoneController = TextEditingController(
      text: widget.profile['emergencyContactPhone']?.toString() ?? '',
    );

    final date = widget.profile['dateOfBirth']?.toString();
    _dateOfBirth = date == null || date.isEmpty
        ? null
        : DateTime.tryParse(date);

    _gender = widget.profile['gender']?.toString();
    _bloodType = _normalizeBloodType(_bloodType);
  }

  @override
  void dispose() {
    _addressController.dispose();
    _emergencyNameController.dispose();
    _emergencyPhoneController.dispose();
    super.dispose();
  }

  Future<void> _selectDate() async {
    final now = DateTime.now();

    final selected = await showDatePicker(
      context: context,
      initialDate: _dateOfBirth ?? DateTime(now.year - 20),
      firstDate: DateTime(1900),
      lastDate: now,
    );

    if (selected != null) {
      setState(() => _dateOfBirth = selected);
    }
  }

  Future<void> _save() async {
    if (!_formKey.currentState!.validate()) return;

    setState(() => _loading = true);

    try {
      await ref
          .read(profileRepositoryProvider)
          .updateMyPatientProfile(
            dateOfBirth: _dateOfBirth == null
                ? null
                : '${_dateOfBirth!.year.toString().padLeft(4, '0')}-'
                      '${_dateOfBirth!.month.toString().padLeft(2, '0')}-'
                      '${_dateOfBirth!.day.toString().padLeft(2, '0')}',
            gender: _gender,
            bloodType: _bloodType,
            address: _addressController.text.trim(),
            emergencyContactName: _emergencyNameController.text.trim(),
            emergencyContactPhone: _emergencyPhoneController.text.trim(),
          );

      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(AppLocalizations.of(context)!.profileUpdated)),
      );

      context.pop(true);
    } catch (e) {
      if (!mounted) return;

      ScaffoldMessenger.of(context)
          .showSnackBar(SnackBar(content: Text(ApiErrorHandler.getMessage(e))));
    } finally {
      if (mounted) setState(() => _loading = false);
    }
  }

  Widget _field(String label, TextEditingController controller) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: TextFormField(
        controller: controller,
        decoration: InputDecoration(
          labelText: label,
          border: const OutlineInputBorder(),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    return Scaffold(
      appBar: AppBar(title: Text(l10n.saveChanges)),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: Form(
          key: _formKey,
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              OutlinedButton.icon(
                onPressed: _selectDate,
                icon: const Icon(Icons.calendar_month),
                label: Text(
                  _dateOfBirth == null
                      ? 'Date of Birth'
                      : '${_dateOfBirth!.year}-'
                            '${_dateOfBirth!.month.toString().padLeft(2, '0')}-'
                            '${_dateOfBirth!.day.toString().padLeft(2, '0')}',
                ),
              ),
              const SizedBox(height: 16),

              DropdownButtonFormField<String>(
                value: _gender,
                decoration: const InputDecoration(
                  labelText: 'Gender',
                  border: OutlineInputBorder(),
                ),
                items: const [
                  DropdownMenuItem(value: 'Male', child: Text('Male')),
                  DropdownMenuItem(value: 'Female', child: Text('Female')),
                ],
                onChanged: (value) => setState(() => _gender = value),
              ),
              const SizedBox(height: 16),

              DropdownButtonFormField<String>(
                value: _bloodType,
                decoration: const InputDecoration(
                  labelText: 'Blood Type',
                  border: OutlineInputBorder(),
                ),
                items: const [
                  DropdownMenuItem(value: 'A+', child: Text('A+')),
                  DropdownMenuItem(value: 'A-', child: Text('A-')),
                  DropdownMenuItem(value: 'B+', child: Text('B+')),
                  DropdownMenuItem(value: 'B-', child: Text('B-')),
                  DropdownMenuItem(value: 'AB+', child: Text('AB+')),
                  DropdownMenuItem(value: 'AB-', child: Text('AB-')),
                  DropdownMenuItem(value: 'O+', child: Text('O+')),
                  DropdownMenuItem(value: 'O-', child: Text('O-')),
                ],
                onChanged: (value) => setState(() => _bloodType = value),
              ),
              const SizedBox(height: 16),

              _field('Address', _addressController),
              _field('Emergency Contact Name', _emergencyNameController),
              _field('Emergency Contact Phone', _emergencyPhoneController),

              const SizedBox(height: 24),

              ElevatedButton(
                onPressed: _loading ? null : _save,
                child: _loading
                    ? const CircularProgressIndicator()
                    : Text(l10n.saveChanges),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
