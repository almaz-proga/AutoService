using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Application.Common;
public class ConflictException(string message) : Exception(message);

