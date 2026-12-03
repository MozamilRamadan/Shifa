import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../l10n/app_localizations.dart';
import 'data/doctor_appointments_providers.dart';

class DoctorAppointmentsScreen extends ConsumerStatefulWidget {
  const DoctorAppointmentsScreen({super.key});

  @override
  ConsumerState<DoctorAppointmentsScreen> createState() =>
      _DoctorAppointmentsScreenState();
}

class _DoctorAppointmentsScreenState
    extends ConsumerState<DoctorAppointmentsScreen> {
  int _pageNumber = 1;
  final int _pageSize = 10;

final Set<int> _updatingAppointments = {};

Future<void> _confirmAppointment(int appointmentId) async {
  setState(() => _updatingAppointments.add(appointmentId));

  try {
    await ref.read(updateAppointmentStatusProvider)(
      appointmentId: appointmentId,
      status: 'Confirmed',
    );

    ref.invalidate(
      doctorAppointmentsProvider((
        pageNumber: _pageNumber,
        pageSize: _pageSize,
      )),
    );

    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Appointment confirmed')),
      );
    }
  } catch (e) {
    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(
        const SnackBar(content: Text('Failed to confirm appointment')),
      );
    }
  } finally {
    if (mounted) {
      setState(() => _updatingAppointments.remove(appointmentId));
    }
  }
}
  @override
  Widget build(BuildContext context) {
    final l10n = AppLocalizations.of(context)!;

    final appointmentsAsync = ref.watch(
      doctorAppointmentsProvider((
        pageNumber: _pageNumber,
        pageSize: _pageSize,
      )),
    );

    return Scaffold(
      appBar: AppBar(
        title: Text(l10n.myAppointments),
      ),
      body: appointmentsAsync.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Text(l10n.failedToLoadAppointments),
              const SizedBox(height: 8),
              ElevatedButton(
                onPressed: () {
                  ref.invalidate(
                    doctorAppointmentsProvider((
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
              final provider = doctorAppointmentsProvider((
                pageNumber: _pageNumber,
                pageSize: _pageSize,
              ));

              ref.invalidate(provider);
              await ref.read(provider.future);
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
                                child: Text(l10n.noAppointments),
                              ),
                            ),
                          ],
                        )
                      : ListView.builder(
                          physics: const AlwaysScrollableScrollPhysics(),
                          itemCount: response.data.length,
                          itemBuilder: (context, index) {
                            final appointment = response.data[index];

                            return Card(
                              margin: const EdgeInsets.symmetric(
                                horizontal: 16,
                                vertical: 6,
                              ),
                              child: ListTile(
                                leading: const CircleAvatar(
                                  child: Icon(Icons.calendar_month),
                                ),
                                title: Text(
                                  'Patient #${appointment.patientId}',
                                ),
                                subtitle: Column(
                                  crossAxisAlignment:
                                      CrossAxisAlignment.start,
                                  children: [
                                    Text(
                                      '${appointment.startAt.toLocal()}',
                                    ),
                                    Text(
                                      '${appointment.status}',
                                    ),
                                    if (appointment.reason != null)
                                      Text(appointment.reason!),
                                  ],
                                ),
                              ),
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
          );
        },
      ),
    );
  }
}