import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:intl/intl.dart';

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

  Color _statusColor(String status) {
    switch (status) {
      case 'Pending':
        return Colors.orange;
      case 'Confirmed':
        return Colors.green;
      case 'Completed':
        return Colors.blue;
      case 'Cancelled':
        return Colors.red;
      case 'NoShow':
        return Colors.deepOrange;
      default:
        return Colors.grey;
    }
  }

  String _statusLabel(String status, AppLocalizations l10n) {
    switch (status) {
      case 'Pending':
        return l10n.pending;
      case 'Confirmed':
        return l10n.confirmed;
      case 'Completed':
        return l10n.completed;
      case 'Cancelled':
        return l10n.cancelled;
      case 'NoShow':
        return l10n.noShow;
      default:
        return status;
    }
  }

  Future<void> _updateStatus(
    int appointmentId,
    String status,
  ) async {
    setState(() => _updatingAppointments.add(appointmentId));

    try {
      await ref.read(updateAppointmentStatusProvider)(
        appointmentId: appointmentId,
        status: status,
      );

      ref.invalidate(
        doctorAppointmentsProvider((
          pageNumber: _pageNumber,
          pageSize: _pageSize,
        )),
      );
    } catch (e) {
      if (!mounted) return;

      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(
          content: Text('Failed to update appointment: $e'),
        ),
      );
    } finally {
      if (mounted) {
        setState(() => _updatingAppointments.remove(appointmentId));
      }
    }
  }

  Future<void> _confirmAndUpdateStatus({
    required int appointmentId,
    required String status,
    required String title,
    required String message,
    required String confirmText,
  }) async {
    final l10n = AppLocalizations.of(context)!;

    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: Text(title),
        content: Text(message),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, false),
            child: Text(l10n.no),
          ),
          TextButton(
            onPressed: () => Navigator.pop(dialogContext, true),
            child: Text(confirmText),
          ),
        ],
      ),
    );

    if (confirmed == true && mounted) {
      await _updateStatus(appointmentId, status);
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

                            final startAt =
                                appointment.startAt.toLocal();
                            final endAt =
                                appointment.endAt.toLocal();

                            final dateFormat =
                                DateFormat.yMMMd(l10n.localeName);
                            final timeFormat =
                                DateFormat.jm(l10n.localeName);

                            final isUpdating =
                                _updatingAppointments.contains(
                              appointment.id,
                            );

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
                                  mainAxisSize: MainAxisSize.min,
                                  children: [
                                    Text(
                                      '${dateFormat.format(startAt)} • '
                                      '${timeFormat.format(startAt)} - '
                                      '${timeFormat.format(endAt)}',
                                    ),
                                    const SizedBox(height: 6),
                                    Container(
                                      padding: const EdgeInsets.symmetric(
                                        horizontal: 10,
                                        vertical: 4,
                                      ),
                                      decoration: BoxDecoration(
                                        color: _statusColor(
                                          appointment.status,
                                        ).withOpacity(0.12),
                                        borderRadius:
                                            BorderRadius.circular(12),
                                      ),
                                      child: Text(
                                        _statusLabel(
                                          appointment.status,
                                          l10n,
                                        ),
                                        style: TextStyle(
                                          color: _statusColor(
                                            appointment.status,
                                          ),
                                          fontWeight: FontWeight.bold,
                                        ),
                                      ),
                                    ),
                                    if (appointment.reason != null)
                                      Padding(
                                        padding:
                                            const EdgeInsets.only(top: 6),
                                        child: Text(
                                          appointment.reason!,
                                        ),
                                      ),
                                  ],
                                ),
                                trailing: isUpdating
                                    ? const SizedBox(
                                        width: 24,
                                        height: 24,
                                        child: CircularProgressIndicator(
                                          strokeWidth: 2,
                                        ),
                                      )
                                    : appointment.status == 'Pending' ||
                                            appointment.status ==
                                                'Confirmed'
                                        ? Wrap(
                                            spacing: 4,
                                            children: [
                                              if (appointment.status ==
                                                  'Pending')
                                                IconButton(
                                                  tooltip:
                                                      'Confirm appointment',
                                                  icon: const Icon(
                                                    Icons
                                                        .check_circle_outline,
                                                    color: Colors.green,
                                                  ),
                                                  onPressed: () =>
                                                      _updateStatus(
                                                    appointment.id,
                                                    'Confirmed',
                                                  ),
                                                ),
                                              IconButton(
                                                tooltip:
                                                    'Cancel appointment',
                                                icon: const Icon(
                                                  Icons.cancel_outlined,
                                                  color: Colors.red,
                                                ),
                                                onPressed: () =>
                                                    _confirmAndUpdateStatus(
                                                  appointmentId:
                                                      appointment.id,
                                                  status: 'Cancelled',
                                                  title: l10n
                                                      .cancelAppointmentTitle,
                                                  message: l10n
                                                      .cancelAppointmentMessage,
                                                  confirmText:
                                                      l10n.yesCancel,
                                                ),
                                              ),
                                              if (appointment.status ==
                                                  'Confirmed')
                                                IconButton(
                                                  tooltip:
                                                      'Complete appointment',
                                                  icon: const Icon(
                                                    Icons.check_circle,
                                                    color: Colors.blue,
                                                  ),
                                                  onPressed: () =>
                                                      _confirmAndUpdateStatus(
                                                    appointmentId:
                                                        appointment.id,
                                                    status: 'Completed',
                                                    title: l10n
                                                        .completeAppointmentTitle,
                                                    message: l10n
                                                        .completeAppointmentMessage,
                                                    confirmText:
                                                        l10n.yesComplete,
                                                  ),
                                                ),
                                              if (appointment.status ==
                                                  'Confirmed')
                                                IconButton(
                                                  tooltip:
                                                      'Mark as No Show',
                                                  icon: const Icon(
                                                    Icons
                                                        .person_off_outlined,
                                                    color: Colors.orange,
                                                  ),
                                                  onPressed: () =>
                                                      _confirmAndUpdateStatus(
                                                    appointmentId:
                                                        appointment.id,
                                                    status: 'NoShow',
                                                    title:
                                                        l10n.noShowTitle,
                                                    message:
                                                        l10n.noShowMessage,
                                                    confirmText:
                                                        l10n.yesNoShow,
                                                  ),
                                                ),
                                            ],
                                          )
                                        : null,
                              ),
                            );
                          },
                        ),
                ),
                if (response.totalPages > 1)
                  Padding(
                    padding: const EdgeInsets.all(16),
                    child: Row(
                      mainAxisAlignment:
                          MainAxisAlignment.spaceBetween,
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
                          onPressed:
                              _pageNumber < response.totalPages
                                  ? () => setState(
                                        () => _pageNumber++,
                                      )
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