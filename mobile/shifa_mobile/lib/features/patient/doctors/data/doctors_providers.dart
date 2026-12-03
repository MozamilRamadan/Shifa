import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/network/api_client.dart';
import 'doctors_repository.dart';
import 'models/doctor_response.dart';

final doctorsRepositoryProvider = Provider<DoctorsRepository>((ref) {
  return DoctorsRepository(ref.watch(dioProvider));
});

final patientDoctorsProvider =
    FutureProvider.family<
      PagedDoctorsResponse,
      ({
        String? searchTerm,
        String? specialization,
        int pageNumber,
        int pageSize,
      })
    >((ref, params) {
      return ref
          .watch(doctorsRepositoryProvider)
          .searchDoctors(
            searchTerm: params.searchTerm,
            specialization: params.specialization,
            pageNumber: params.pageNumber,
            pageSize: params.pageSize,
          );
    });
