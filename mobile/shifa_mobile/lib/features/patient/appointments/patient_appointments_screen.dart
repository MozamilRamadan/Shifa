
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'data/appointments_providers.dart';

class PatientAppointmentsScreen extends ConsumerStatefulWidget {
  const PatientAppointmentsScreen({super.key});

  @override
  ConsumerState<PatientAppointmentsScreen> createState() =>
      _PatientAppointmentsScreenState();
}

class _PatientAppointmentsScreenState
    extends ConsumerState<PatientAppointmentsScreen> {
  int _pageNumber = 1;
  static const int _pageSize = 10;

  @override
  Widget build(BuildContext context) {
    final appointmentsAsync = ref.watch(
      patientAppointmentsProvider(
        (pageNumber: _pageNumber, pageSize: _pageSize),
      ),
    );

    return Scaffold(
      appBar: AppBar(
        title: const Text('My Appointments'),
      ),
      body: appointmentsAsync.when(
        loading: () => const Center(
          child: CircularProgressIndicator(),
        ),
        error: (error, stackTrace) => Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text('Failed to load appointments.'),
              const SizedBox(height: 12),
              FilledButton(
                onPressed: () {
                  ref.invalidate(
                    patientAppointmentsProvider(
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
                patientAppointmentsProvider(
                  (pageNumber: _pageNumber, pageSize: _pageSize),
                ).future,
              ),
              child: ListView(
                children: const [
                  SizedBox(height: 250),
                  Center(child: Text('No appointments found.')),
                ],
              ),
            );
          }

          return RefreshIndicator(
            onRefresh: () => ref.refresh(
              patientAppointmentsProvider(
                (pageNumber: _pageNumber, pageSize: _pageSize),
              ).future,
            ),
            child: ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: response.data.length + 1,
              itemBuilder: (context, index) {
                if (index == response.data.length) {
                  return _buildPagination(response.totalPages);
                }

                final appointment = response.data[index];

                return Card(
                  margin: const EdgeInsets.only(bottom: 12),
                  child: ListTile(
                    leading: const CircleAvatar(
                      child: Icon(Icons.calendar_month),
                    ),
                    title: Text('Appointment #${appointment.id}'),
                    subtitle: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Text(
                          'Date: ${appointment.startAt.toLocal().toString().split(' ').first}',
                        ),
                        Text(
                          'Time: ${TimeOfDay.fromDateTime(appointment.startAt.toLocal()).format(context)}',
                        ),
                        Text('Status: ${appointment.status}'),
                        if (appointment.reason != null)
                          Text('Reason: ${appointment.reason}'),
                      ],
                    ),
                    isThreeLine: true,
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => _showAppointmentDetails(
                      context,
                      appointment,
                    ),
                  ),
                );
              },
            ),
          );
        },
      ),
    );
  }

  Widget _buildPagination(int totalPages) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 16),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        children: [
          Text('Page $_pageNumber of $totalPages'),
          Row(
            children: [
              IconButton(
                onPressed: _pageNumber > 1
                    ? () => setState(() => _pageNumber--)
                    : null,
                icon: const Icon(Icons.chevron_left),
              ),
              IconButton(
                onPressed: _pageNumber < totalPages
                    ? () => setState(() => _pageNumber++)
                    : null,
                icon: const Icon(Icons.chevron_right),
              ),
            ],
          ),
        ],
      ),
    );
  }

  void _showAppointmentDetails(
    BuildContext context,
    dynamic appointment,
  ) {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      builder: (context) {
        return SafeArea(
          child: Padding(
            padding: const EdgeInsets.all(20),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Text(
                  'Appointment #${appointment.id}',
                  style: Theme.of(context).textTheme.headlineSmall,
                ),
                const SizedBox(height: 16),
                _detail('Status', appointment.status),
                _detail('Reason', appointment.reason),
                _detail('Notes', appointment.notes),
                _detail(
                  'Start',
                  appointment.startAt.toLocal().toString(),
                ),
                _detail(
                  'End',
                  appointment.endAt.toLocal().toString(),
                ),
                _detail('Doctor ID', appointment.doctorId.toString()),
              ],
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
