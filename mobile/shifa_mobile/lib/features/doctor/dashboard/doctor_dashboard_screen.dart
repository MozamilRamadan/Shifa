import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../auth/presentation/auth_controller.dart';

class DoctorDashboardScreen extends ConsumerWidget {
  const DoctorDashboardScreen({super.key});

  Future<void> _logout(BuildContext context, WidgetRef ref) async {
    try {
      await ref.read(authControllerProvider.notifier).logout();
    } catch (_) {}

    if (context.mounted) {
      context.go('/login');
    }
  }

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    

    return Scaffold(
      appBar: AppBar(
        title: const Text('Shifa - Doctor'),
        actions: [
          IconButton(
            tooltip: 'Logout',
            icon: const Icon(Icons.logout),
            onPressed: () => _logout(context, ref),
          ),
        ],
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _DoctorFeatureCard(
              icon: Icons.people_outline,
              title: 'My Patients',
              description: 'View patients with active permissions',
              route: '/doctor-patients',
            ),
            _DoctorFeatureCard(
              icon: Icons.folder_shared_outlined,
              title: 'Medical Records',
              description: 'Manage patient medical records',
              route: '/doctor-records',
            ),
            _DoctorFeatureCard(
              icon: Icons.calendar_month_outlined,
              title: 'Appointments',
              description: 'Manage your appointments',
              route: '/doctor-appointments',
            ),
            _DoctorFeatureCard(
              icon: Icons.security_outlined,
              title: 'Permission Requests',
              description: 'Review patient access requests',
              route: '/doctor-permissions',
            ),
          ],
        ),
      ),
    );
  }
}

class _DoctorFeatureCard extends StatelessWidget {
  const _DoctorFeatureCard({
    required this.icon,
    required this.title,
    required this.description,
    required this.route,
  });

  final IconData icon;
  final String title;
  final String description;
  final String route;

  @override
  Widget build(BuildContext context) {
    final color = Theme.of(context).colorScheme.primary;

    return Card(
      margin: const EdgeInsets.only(bottom: 12),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: () => context.push(route),
        child: ListTile(
          contentPadding: const EdgeInsets.all(16),
          leading: Icon(icon, size: 32, color: color),
          title: Text(
            title,
            style: const TextStyle(fontWeight: FontWeight.bold),
          ),
          subtitle: Padding(
            padding: const EdgeInsets.only(top: 5),
            child: Text(description),
          ),
          trailing: const Icon(Icons.arrow_forward_ios, size: 16),
        ),
      ),
    );
  }
}
