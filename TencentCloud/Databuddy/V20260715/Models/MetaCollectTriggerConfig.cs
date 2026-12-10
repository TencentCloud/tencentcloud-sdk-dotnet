/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class MetaCollectTriggerConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>周期类型，必填。取值：</p><ul><li>ONE_TIME_CYCLE：一次性（不周期触发，创建时立即运行一次，CrontabExpression 不填）</li><li>HOUR_CYCLE：每小时，CrontabExpression 形如 0 30 * * * ?</li><li>DAY_CYCLE：每天，CrontabExpression 形如 0 0 2 * * ?</li><li>WEEK_CYCLE：每周，CrontabExpression 形如 0 0 2 ? * MON,THU</li><li>MONTH_CYCLE：每月，CrontabExpression 形如 0 0 2 1,15,L * ?</li></ul><p>不支持分钟级、年级周期；最小触发间隔 1 小时</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleType")]
        public string CycleType{ get; set; }

        /// <summary>
        /// <p>配置方式，选填。仅支持 COMMON（常规，按 CycleType 配置周期），不填默认 COMMON</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigMode")]
        public string ConfigMode{ get; set; }

        /// <summary>
        /// <p>Cron 表达式（Quartz 6 段：秒 分 时 日 月 周），CycleType 非 ONE_TIME_CYCLE 时必填；须与 CycleType 及 Minute / Hour / WeekDays / MonthDays 明细一致</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrontabExpression")]
        public string CrontabExpression{ get; set; }

        /// <summary>
        /// <p>调度时区（IANA 时区名），选填，如 Asia/Shanghai、UTC；不填默认 Asia/Shanghai</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchedulerTimeZone")]
        public string SchedulerTimeZone{ get; set; }

        /// <summary>
        /// <p>调度生效起始时间（毫秒时间戳），选填，0 表示不限</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>调度生效截止时间（毫秒时间戳），选填，0 表示不限；非 0 时必须大于 StartTime</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>周期明细-分钟（0~59），选填；HOUR_CYCLE 时用于前端回显，须与 CrontabExpression 分钟位一致</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Minute")]
        public long? Minute{ get; set; }

        /// <summary>
        /// <p>周期明细-小时（0~23），选填；DAY_CYCLE / WEEK_CYCLE / MONTH_CYCLE 时用于前端回显，须与 CrontabExpression 小时位一致</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public long? Hour{ get; set; }

        /// <summary>
        /// <p>周期明细-星期，选填；WEEK_CYCLE 时用于前端回显。取值 1~7（1=周一 … 7=周日），须与 CrontabExpression 星期位一致</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WeekDays")]
        public long?[] WeekDays{ get; set; }

        /// <summary>
        /// <p>周期明细-日期，选填；MONTH_CYCLE 时用于前端回显。取值 1~31，-1 表示月末（Cron 中的 L），须与 CrontabExpression 日期位一致</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthDays")]
        public long?[] MonthDays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CycleType", this.CycleType);
            this.SetParamSimple(map, prefix + "ConfigMode", this.ConfigMode);
            this.SetParamSimple(map, prefix + "CrontabExpression", this.CrontabExpression);
            this.SetParamSimple(map, prefix + "SchedulerTimeZone", this.SchedulerTimeZone);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Minute", this.Minute);
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
            this.SetParamArraySimple(map, prefix + "WeekDays.", this.WeekDays);
            this.SetParamArraySimple(map, prefix + "MonthDays.", this.MonthDays);
        }
    }
}

