
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../app/localization/language_selector.dart';
import '../../../app/theme/app_theme.dart';
import '../../../l10n/app_localizations.dart';
import 'auth_controller.dart';

class WelcomeScreen extends ConsumerWidget {
  const WelcomeScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final authState = ref.watch(authControllerProvider);
    final l10n = AppLocalizations.of(context)!;

    ref.listen(authControllerProvider, (previous, next) {
      next.whenData((user) {
        if (user == null || !context.mounted) return;

        final destination = user.roles.contains('Doctor')
            ? '/doctor-dashboard'
            : '/patient-dashboard';

        context.go(destination);
      });
    });

    if (authState.isLoading) {
      return const Scaffold(
        body: Center(child: CircularProgressIndicator()),
      );
    }

    return Scaffold(
      body: SafeArea(
        child: Stack(
          children: [
            Positioned(
              top: 12,
              right: 16,
              child: const LanguageSelector(),
            ),
            Center(
              child: Padding(
                padding: const EdgeInsets.all(24),
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    const Icon(
                      Icons.health_and_safety_rounded,
                      size: 80,
                      color: AppTheme.secondary,
                    ),
                    const SizedBox(height: 20),
                    const Text(
                      'Shifa',
                      style: TextStyle(
                        fontSize: 36,
                        fontWeight: FontWeight.bold,
                        color: AppTheme.primary,
                      ),
                    ),
                    const SizedBox(height: 8),
                    Text(
                      'Smart Healthcare Platform',
                      style: Theme.of(context).textTheme.bodyLarge,
                    ),
                    const SizedBox(height: 32),
                    ElevatedButton(
                      onPressed: () => context.go('/login'),
                      child: Text(l10n.welcome),
                    ),
                    const SizedBox(height: 16),
                    const Text('Your health, our priority'),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
