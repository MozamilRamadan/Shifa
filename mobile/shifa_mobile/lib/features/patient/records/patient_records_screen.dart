
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'data/patient_records_providers.dart';

class PatientRecordsScreen extends ConsumerStatefulWidget {
  const PatientRecordsScreen({super.key});

  @override
  ConsumerState<PatientRecordsScreen> createState() =>
      _PatientRecordsScreenState();
}

class _PatientRecordsScreenState
    extends ConsumerState<PatientRecordsScreen> {
  int _pageNumber = 1;
  static const int _pageSize = 10;

  @override
  Widget build(BuildContext context) {
    final recordsAsync = ref.watch(
      patientRecordsProvider(
        (pageNumber: _pageNumber, pageSize: _pageSize),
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
                      (pageNumber: _pageNumber, pageSize: _pageSize),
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
            return RefreshIndicator(
              onRefresh: () => ref.refresh(
                patientRecordsProvider(
                  (pageNumber: _pageNumber, pageSize: _pageSize),
                ).future,
              ),
              child: ListView(
                children: const [
                  SizedBox(height: 250),
                  Center(child: Text('No medical records found.')),
                ],
              ),
            );
          }

          return RefreshIndicator(
            onRefresh: () => ref.refresh(
              patientRecordsProvider(
                (pageNumber: _pageNumber, pageSize: _pageSize),
              ).future,
            ),
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: response.data.length + 1,
              itemBuilder: (context, index) {
                if (index == response.data.length) {
                  return Padding(
                    padding: const EdgeInsets.symmetric(vertical: 16),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Text(
                          'Page $_pageNumber of ${response.totalPages}',
                        ),
                        Row(
                          children: [
                            IconButton(
                              onPressed: _pageNumber > 1
                                  ? () {
                                      setState(() => _pageNumber--);
                                    }
                                  : null,
                              icon: const Icon(Icons.chevron_left),
                            ),
                            IconButton(
                              onPressed: _pageNumber < response.totalPages
                                  ? () {
                                      setState(() => _pageNumber++);
                                    }
                                  : null,
                              icon: const Icon(Icons.chevron_right),
                            ),
                          ],
                        ),
                      ],
                    ),
                  );
                }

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
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => _showRecordDetails(context, record),
                  ),
                );
              },
            ),
          );
        },
      ),
    );
  }

  void _showRecordDetails(
    BuildContext context,
    dynamic record,
  ) {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      builder: (context) {
        return SafeArea(
          child: Padding(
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
                  Text(
                    'Attachments',
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  if (record.files.isEmpty)
                    const Text('No attachments.')
                  else
                    ...record.files.map<Widget>(
                      (file) => ListTile(
                        contentPadding: EdgeInsets.zero,
                        leading: const Icon(Icons.attach_file),
                        title: Text(file.fileName),
                        subtitle: Text(file.fileType),
                      ),
                    ),
                ],
              ),
            ),
          ),
        );
      },
    );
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
}
