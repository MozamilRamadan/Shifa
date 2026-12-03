
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../l10n/app_localizations.dart';
import 'locale_controller.dart';

class LanguageSelector extends ConsumerWidget {
  const LanguageSelector({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final locale = ref.watch(localeProvider);
    final localizations = AppLocalizations.of(context)!;

    final currentLanguage = locale?.languageCode ?? 'en';

    return PopupMenuButton<String>(
      tooltip: localizations.selectLanguage,
      initialValue: currentLanguage,
      onSelected: (languageCode) {
        ref.read(localeProvider.notifier).setLocale(
          Locale(languageCode),
        );
      },
      itemBuilder: (context) => [
        PopupMenuItem(
          value: 'en',
          child: Text(localizations.english),
        ),
        PopupMenuItem(
          value: 'ar',
          child: Text(localizations.arabic),
        ),
      ],
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          const Icon(Icons.language),
          const SizedBox(width: 8),
          Text(localizations.language),
        ],
      ),
    );
  }
}
