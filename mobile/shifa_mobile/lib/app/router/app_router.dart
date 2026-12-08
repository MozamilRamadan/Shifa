import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:shifa_mobile/features/profile/presentation/change_password_screen';

import '../../features/doctor/records/doctor_record_details_screen.dart';
import '../../features/patient/dashboard/patient_shell_screen.dart';
import '../../features/profile/patient/edit_patient_profile_screen.dart';
import '../../features/patient/records/patient_records_screen.dart';
import '../../features/patient/appointments/patient_appointments_screen.dart';
import '../../features/patient/doctors/patient_doctors_screen.dart';
import '../../features/patient/permissions/patient_permissions_screen.dart';
import '../../features/auth/presentation/auth_controller.dart';
import '../../features/auth/presentation/register_screen.dart';
import '../../features/auth/presentation/welcome_screen.dart';
import '../../features/auth/presentation/login_screen.dart';
import '../../features/doctor/dashboard/doctor_dashboard_screen.dart';
import '../../features/doctor/patients/doctor_patients_screen.dart';
import '../../features/doctor/records/doctor_records_screen.dart';
import '../../features/doctor/appointments/doctor_appointments_screen.dart';
import '../../features/doctor/permissions/doctor_permissions_screen.dart';
import '../../features/profile/doctor/doctor_profile_screen.dart';
import '../../features/profile/patient/patient_profile_screen.dart';
import '../../features/profile/become_doctor_screen.dart';
import '../../features/profile/doctor/edit_doctor_profile_screen.dart';

final appRouterProvider = Provider<GoRouter>((ref) {
  final router = GoRouter(
    initialLocation: '/',

    redirect: (context, state) {
      final authState = ref.read(authControllerProvider);
      final location = state.matchedLocation;

      final isPatientRoute = location.startsWith('/patient-');
      final isDoctorRoute = location.startsWith('/doctor-');
      final isProtectedRoute = isPatientRoute || isDoctorRoute;

      if (authState.isLoading) {
        return isProtectedRoute ? '/' : null;
      }

      final user = authState.asData?.value;

      if (user == null) {
        return isProtectedRoute ? '/login' : null;
      }

      final isDoctor = user.roles.contains('Doctor');
      final isPatient = user.roles.contains('Patient');

      final dashboard = isDoctor
          ? '/doctor-dashboard'
          : isPatient
          ? '/patient-dashboard'
          : null;

      if (dashboard == null) return '/login';

      if (location == '/' || location == '/login' || location == '/register') {
        return dashboard;
      }

      if (isPatientRoute && !isPatient) return dashboard;
      if (isDoctorRoute && !isDoctor) return dashboard;

      return null;
    },

    routes: [
      GoRoute(
        path: '/',
        name: 'welcome',
        builder: (context, state) => const WelcomeScreen(),
      ),
      GoRoute(
        path: '/login',
        name: 'login',
        builder: (context, state) => const LoginScreen(),
      ),
      GoRoute(
        path: '/register',
        builder: (context, state) => const RegisterScreen(),
      ),
      GoRoute(
        path: '/doctor-dashboard',
        name: 'doctor-dashboard',
        builder: (context, state) => const DoctorDashboardScreen(),
      ),
      GoRoute(
        path: '/patient-records',
        builder: (context, state) => const PatientRecordsScreen(),
      ),
      GoRoute(
        path: '/patient-appointments',
        builder: (context, state) => const PatientAppointmentsScreen(),
      ),
      GoRoute(
        path: '/patient-doctors',
        builder: (context, state) => const PatientDoctorsScreen(),
      ),
      GoRoute(
        path: '/patient-permissions',
        builder: (context, state) => const PatientPermissionsScreen(),
      ),
      GoRoute(
        path: '/patient-profile',
        builder: (context, state) => const PatientProfileScreen(),
      ),
      GoRoute(
        path: '/patient-dashboard',
        name: 'patient-dashboard',
        builder: (context, state) => const PatientShellScreen(),
      ),
      GoRoute(
        path: '/doctor-patients',
        builder: (context, state) => const DoctorPatientsScreen(),
      ),
      GoRoute(
        path: '/doctor-records',
        builder: (context, state) =>
            DoctorRecordsScreen(patientId: state.extra as int),
      ),
      GoRoute(
        path: '/doctor-appointments',
        builder: (context, state) => const DoctorAppointmentsScreen(),
      ),
      GoRoute(
        path: '/doctor-permissions',
        builder: (context, state) => const DoctorPermissionsScreen(),
      ),
      GoRoute(
        path: '/doctor-record-details',
        builder: (context, state) =>
            DoctorRecordDetailsScreen(recordId: state.extra as int),
      ),
      GoRoute(
        path: '/change-password',
        builder: (context, state) => const ChangePasswordScreen(),
      ),
      GoRoute(
        path: '/doctor-profile',
        name: 'doctor-profile',
        builder: (context, state) => const DoctorProfileScreen(),
      ),
      GoRoute(
        path: '/patient-become-doctor',
        name: 'patient-become-doctor',
        builder: (context, state) => const BecomeDoctorScreen(),
      ),
      GoRoute(
        path: '/patient-edit-profile',
        builder: (context, state) => EditPatientProfileScreen(
          profile: state.extra as Map<String, dynamic>,
        ),
      ),
      GoRoute(
        path: '/doctor-edit-profile',
        builder: (context, state) => EditDoctorProfileScreen(
          profile: state.extra as Map<String, dynamic>,
        ),
      ),
    ],
  );

  ref.listen(authControllerProvider, (previous, next) {
    router.refresh();
  });

  ref.onDispose(router.dispose);

  return router;
});
