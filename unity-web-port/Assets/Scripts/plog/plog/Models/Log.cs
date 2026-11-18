using System;
using System.Collections.Generic;

namespace plog.Models
{
	public record Log
	{
		public readonly Level Level;

		public readonly string Message;

		public object? Context;

		public IEnumerable<Tag>? ExtraTags;

		public string? StackTrace;

		public DateTime Timestamp = DateTime.UtcNow;

		public Log(string Message, Level Level, IEnumerable<Tag>? ExtraTags = null, string? StackTrace = null, object? Context = null)
		{
			this.Message = Message;
			this.Level = Level;
			this.ExtraTags = ExtraTags;
			this.StackTrace = StackTrace;
			this.Context = Context;
		}

		public void Deconstruct(out string Message, out Level Level, out IEnumerable<Tag>? ExtraTags, out string? StackTrace, out object? Context)
		{
			Message = this.Message;
			Level = this.Level;
			ExtraTags = this.ExtraTags;
			StackTrace = this.StackTrace;
			Context = this.Context;
		}
	}
}
