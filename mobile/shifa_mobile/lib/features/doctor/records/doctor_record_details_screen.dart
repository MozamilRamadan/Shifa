import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_records_providers.dart';

class DoctorRecordDetailsScreen extends ConsumerWidget {
  final int recordId;

  const DoctorRecordDetailsScreen({
    super.key,
    required this.recordId,
  });

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final l10n = AppLocalizations.of(context)!;
    final recordAsync = ref.watch(
      doctorRecordDetailsProvider(recordId),
    );

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.medicalRecords),
      ),
      body: recordAsync.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadRecords),
              ElevatedButton(
                onPressed: () {
                  ref.invalidate(
                    doctorRecordDetailsProvider(recordId),
                  );
                },
                child: Text(l10n.retry),
              ),
            ],
          ),
        ),
        data: (record) => ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Text(
              record.title,
              style: Theme.of(context).textTheme.headlineSmall,
            ),
            const SizedBox(height: 16),
            _DetailRow(
              label: l10n.diagnosis,
              value: record.diagnosis,
            ),
            if (record.description != null)
              _DetailRow(
                label: l10n.description,
                value: record.description!,
              ),
            if (record.treatment != null)
              _DetailRow(
                label: l10n.treatment,
                value: record.treatment!,
              ),
            if (record.prescription != null)
              _DetailRow(
                label: l10n.prescription,
                value: record.prescription!,
              ),
            _DetailRow(
              label: l10n.doctor,
              value: record.doctorName,
            ),
            _DetailRow(
              label: l10n.recordDate,
              value: record.recordDate
                  .toLocal()
                  .toString()
                  .split(' ')
                  .first,
            ),
            const SizedBox(height: 16),
            if (record.files.isNotEmpty) ...[
              Text(
                l10n.attachments,
                style: Theme.of(context).textTheme.titleMedium,
              ),
              ...record.files.map(
                (file) => ListTile(
                  leading: const Icon(Icons.attach_file),
                  title: Text(file.fileName),
                  subtitle: Text(file.fileType),
                ),
              ),
            ],
          ],
        ),
      ),
    );
  }
}

class _DetailRow extends StatelessWidget {
  final String label;
  final String value;

  const _DetailRow({
    required this.label,
    required this.value,
  });

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            label,
            style: Theme.of(context).textTheme.titleSmall,
          ),
          const SizedBox(height: 4),
          Text(value),
        ],
      ),
    );
  }
}