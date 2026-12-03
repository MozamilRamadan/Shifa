import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_records_providers.dart';

class DoctorRecordsScreen extends ConsumerStatefulWidget {
  final int patientId;

  const DoctorRecordsScreen({
    super.key,
    required this.patientId,
  });

  @override
  ConsumerState<DoctorRecordsScreen> createState() =>
      _DoctorRecordsScreenState();
}

class _DoctorRecordsScreenState
    extends ConsumerState<DoctorRecordsScreen> {
  int _pageNumber = 1;
  final int _pageSize = 10;

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    final provider = doctorPatientRecordsProvider((
      patientId: widget.patientId,
      pageNumber: _pageNumber,
      pageSize: _pageSize,
    ));

    final recordsAsync = ref.watch(provider);

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.medicalRecords),
        actions: [
          IconButton(
            icon: const Icon(Icons.add),
            tooltip: l10n.createMedicalRecord,
            onPressed: () async {
              final created = await context.push<bool>(
                '/doctor-create-record',
                extra: widget.patientId,
              );

              if (created == true && mounted) {
                ref.invalidate(provider);
              }
            },
          ),
        ],
      ),
      body: recordsAsync.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadRecords),
              const SizedBox(height: 8),
              ElevatedButton(
                onPressed: () => ref.invalidate(provider),
                child: Text(l10n.retry),
              ),
            ],
          ),
        ),
        data: (response) => Column(
          children: [
            Expanded(
              child: RefreshIndicator(
                onRefresh: () async {
                  ref.invalidate(provider);
                  await ref.read(provider.future);
                },
                child: response.data.isEmpty
                    ? ListView(
                        physics: const AlwaysScrollableScrollPhysics(),
                        children: [
                          SizedBox(
                            height: 300,
                            child: Center(
                              child: Text(l10n.noMedicalRecords),
                            ),
                          ),
                        ],
                      )
                    : ListView.builder(
                        physics: const AlwaysScrollableScrollPhysics(),
                        itemCount: response.data.length,
                        itemBuilder: (context, index) {
                          final record = response.data[index];

                          return Card(
                            margin: const EdgeInsets.symmetric(
                              horizontal: 12,
                              vertical: 6,
                            ),
                            child: ListTile(
                              onTap: () {
                                context.push(
                                  '/doctor-record-details',
                                  extra: record.id,
                                );
                              },
                              title: Text(record.title),
                              subtitle: Column(
                                crossAxisAlignment:
                                    CrossAxisAlignment.start,
                                children: [
                                  Text(
                                    '${l10n.diagnosis}: ${record.diagnosis}',
                                  ),
                                  Text(
                                    '${l10n.doctor}: ${record.doctorName}',
                                  ),
                                  Text(
                                    '${l10n.recordDate}: '
                                    '${record.recordDate.toLocal().toString().split(' ').first}',
                                  ),
                                ],
                              ),
                              isThreeLine: true,
                              trailing: const Icon(
                                Icons.chevron_right,
                              ),
                            ),
                          );
                        },
                      ),
              ),
            ),
            if (response.totalPages > 1)
              Padding(
                padding: const EdgeInsets.all(16),
                child: Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    TextButton(
                      onPressed: _pageNumber > 1
                          ? () => setState(() => _pageNumber--)
                          : null,
                      child: Text(l10n.previous),
                    ),
                    Text(
                      '$_pageNumber / ${response.totalPages}',
                    ),
                    TextButton(
                      onPressed: _pageNumber < response.totalPages
                          ? () => setState(() => _pageNumber++)
                          : null,
                      child: Text(l10n.next),
                    ),
                  ],
                ),
              ),
          ],
        ),
      ),
    );
  }
}