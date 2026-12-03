
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'data/patient_records_providers.dart';

class PatientRecordsScreen extends ConsumerWidget {
  const PatientRecordsScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final recordsAsync = ref.watch(
      patientRecordsProvider(
        (pageNumber: 1, pageSize: 10),
      ),
    );

    return Scaffold(
      appBar: AppBar(
        title: const Text('Medical Records'),
      ),
      body: recordsAsync.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text('Failed to load medical records.'),
              const SizedBox(height: 12),
              FilledButton(
                onPressed: () {
                  ref.invalidate(
                    patientRecordsProvider(
                      (pageNumber: 1, pageSize: 10),
                    ),
                  );
                },
                child: const Text('Retry'),
              ),
            ],
          ),
        ),
        data: (response) {
          if (response.data.isEmpty) {
            return const Center(
              child: Text('No medical records found.'),
            );
          }

          return RefreshIndicator(
            onRefresh: () => ref.refresh(
              patientRecordsProvider(
                (pageNumber: 1, pageSize: 10),
              ).future,
            ),
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: response.data.length,
              itemBuilder: (context, index) {
                final record = response.data[index];

                return Card(
                  margin: const EdgeInsets.only(bottom: 12),
                  child: ListTile(
                    leading: const CircleAvatar(
                      child: Icon(Icons.medical_information),
                    ),
                    title: Text(record.title),
                    subtitle: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text('Diagnosis: ${record.diagnosis}'),
                        Text('Doctor: ${record.doctorName}'),
                        Text(
                          'Date: ${record.recordDate.toLocal().toString().split(' ').first}',
                        ),
                      ],
                    ),
                    isThreeLine: true,
                    onTap: () {
  showModalBottomSheet(
    context: context,
    isScrollControlled: true,
    builder: (context) {
      return Padding(
        padding: const EdgeInsets.all(20),
        child: SingleChildScrollView(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(
                record.title,
                style: Theme.of(context).textTheme.headlineSmall,
              ),
              const SizedBox(height: 16),
              _detail('Diagnosis', record.diagnosis),
              _detail('Doctor', record.doctorName),
              _detail('Description', record.description),
              _detail('Treatment', record.treatment),
              _detail('Prescription', record.prescription),
              _detail(
                'Date',
                record.recordDate.toLocal().toString().split(' ').first,
              ),
              const Divider(),
              const Text(
                'Attachments',
                style: TextStyle(fontWeight: FontWeight.bold),
              ),
              if (record.files.isEmpty)
                const Text('No attachments.')
              else
                ...record.files.map(
                  (file) => ListTile(
                    leading: const Icon(Icons.attach_file),
                    title: Text(file.fileName),
                    subtitle: Text(file.fileType),
                  ),
                ),
            ],
          ),
        ),
      );
    },
  );
},
                  ),
                );
              },
            ),
          );
        },
      ),
    );
  }
}

Widget _detail(String label, String? value) {
  if (value == null || value.isEmpty) {
    return const SizedBox.shrink();
  }

  return Padding(
    padding: const EdgeInsets.only(bottom: 12),
    child: Text('$label: $value'),
  );
}