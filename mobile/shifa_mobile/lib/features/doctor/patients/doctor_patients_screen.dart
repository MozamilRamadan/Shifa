import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_patients_providers.dart';

class DoctorPatientsScreen extends ConsumerStatefulWidget {
  const DoctorPatientsScreen({super.key});

  @override
  ConsumerState<DoctorPatientsScreen> createState() =>
      _DoctorPatientsScreenState();
}

class _DoctorPatientsScreenState extends ConsumerState<DoctorPatientsScreen> {
  int _pageNumber = 1;
  final int _pageSize = 10;

  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    final patientsAsync = ref.watch(
      doctorApprovedPatientsProvider((
        pageNumber: _pageNumber,
        pageSize: _pageSize,
      )),
    );

    return Scaffold(
      appBar: AppBar(title: Text(l10n.myPatients)),
      body: patientsAsync.when(
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadPatients),
              const SizedBox(height: 8),
              ElevatedButton(
                onPressed: () {
                  ref.invalidate(
                    doctorApprovedPatientsProvider((
                      pageNumber: _pageNumber,
                      pageSize: _pageSize,
                    )),
                  );
                },
                child: Text(l10n.retry),
              ),
            ],
          ),
        ),
        data: (response) {
          return RefreshIndicator(
            onRefresh: () async {
              ref.invalidate(
                doctorApprovedPatientsProvider((
                  pageNumber: _pageNumber,
                  pageSize: _pageSize,
                )),
              );

              await ref.read(
                doctorApprovedPatientsProvider((
                  pageNumber: _pageNumber,
                  pageSize: _pageSize,
                )).future,
              );
            },
            child: Column(
              children: [
                Expanded(
                  child: response.data.isEmpty
                      ? ListView(
                          physics: const AlwaysScrollableScrollPhysics(),
                          children: [
                            SizedBox(
                              height: 300,
                              child: Center(
                                child: Text(l10n.noApprovedPatients),
                              ),
                            ),
                          ],
                        )
                      : ListView.builder(
                          physics: const AlwaysScrollableScrollPhysics(),
                          itemCount: response.data.length,
                          itemBuilder: (context, index) {
                            final patient = response.data[index];

                            return ListTile(
                              onTap: () {
                                context.push(
                                  '/doctor-records',
                                  extra: patient.patientId,
                                );
                              },
                              leading: const CircleAvatar(
                                child: Icon(Icons.person),
                              ),
                              title: Text(patient.fullName),
                              subtitle: Text(l10n.approved),
                            );
                          },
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
                        Text('$_pageNumber / ${response.totalPages}'),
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
          );
        },
      ),
    );
  }
}
