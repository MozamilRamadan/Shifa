import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import 'doctor_appointments_repository.dart';
import 'models/paged_doctor_appointments_response.dart';

final doctorAppointmentsRepositoryProvider =
    Provider<DoctorAppointmentsRepository>((ref) {
      final dio = ref.watch(dioProvider);
      return DoctorAppointmentsRepository(dio);
    });

final doctorAppointmentsProvider =
    FutureProvider.family<
      PagedDoctorAppointmentsResponse,
      ({int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(doctorAppointmentsRepositoryProvider)
          .getMyAppointments(
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });
final updateAppointmentStatusProvider =
    Provider<
      Future<void> Function({
        required int appointmentId,
        required String status,
        String? notes,
      })
    >((ref) {
      final repository = ref.watch(doctorAppointmentsRepositoryProvider);

      return ({
        required int appointmentId,
        required String status,
        String? notes,
      }) {
        return repository.updateAppointmentStatus(
          appointmentId: appointmentId,
          status: status,
          notes: notes,
        );
      };
    });
