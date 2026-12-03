import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import 'appointments_repository.dart';
import 'models/appointment_response.dart';

final appointmentsRepositoryProvider = Provider<AppointmentsRepository>((ref) {
  return AppointmentsRepository(ref.watch(dioProvider));
});

final patientAppointmentsProvider =
    FutureProvider.family<
      PagedAppointmentsResponse,
      ({int pageNumber, int pageSize})
    >((ref, params) {
      return ref
          .watch(appointmentsRepositoryProvider)
          .getMyAppointments(
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });
