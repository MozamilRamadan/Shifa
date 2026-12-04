import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:shifa_mobile/core/network/api_client.dart';

import 'doctor_permissions_repository.dart';

final doctorPermissionsRepositoryProvider =
    Provider<DoctorPermissionsRepository>((ref) {
      return DoctorPermissionsRepository(ref.watch(dioProvider));
    });
