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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class BackupPlan : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>备份周期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPeriod")]
        public string BackupPeriod{ get; set; }

        /// <summary>
        /// <p>数据备份保留时长。单位：天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BaseBackupRetentionPeriod")]
        public ulong? BaseBackupRetentionPeriod{ get; set; }

        /// <summary>
        /// <p>开始备份的最早时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinBackupStartTime")]
        public string MinBackupStartTime{ get; set; }

        /// <summary>
        /// <p>开始备份的最晚时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBackupStartTime")]
        public string MaxBackupStartTime{ get; set; }

        /// <summary>
        /// <p>备份类型</p><p>枚举值：</p><ul><li>physical： 物理备份</li><li>logical： 逻辑备份</li><li>snapshot： 快照备份</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupMethod")]
        public string BackupMethod{ get; set; }

        /// <summary>
        /// <p>备份计划ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanId")]
        public string PlanId{ get; set; }

        /// <summary>
        /// <p>备份计划自定义名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanName")]
        public string PlanName{ get; set; }

        /// <summary>
        /// <p>日志备份保留时长。单位：天</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogBackupRetentionPeriod")]
        public ulong? LogBackupRetentionPeriod{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// <p>最近一次的修改时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// <p>备份计划类型。系统默认创建的为default，自定义的为custom。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlanType")]
        public string PlanType{ get; set; }

        /// <summary>
        /// <p>备份周期类型。当前支持week、month。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackupPeriodType")]
        public string BackupPeriodType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BackupPeriod", this.BackupPeriod);
            this.SetParamSimple(map, prefix + "BaseBackupRetentionPeriod", this.BaseBackupRetentionPeriod);
            this.SetParamSimple(map, prefix + "MinBackupStartTime", this.MinBackupStartTime);
            this.SetParamSimple(map, prefix + "MaxBackupStartTime", this.MaxBackupStartTime);
            this.SetParamSimple(map, prefix + "BackupMethod", this.BackupMethod);
            this.SetParamSimple(map, prefix + "PlanId", this.PlanId);
            this.SetParamSimple(map, prefix + "PlanName", this.PlanName);
            this.SetParamSimple(map, prefix + "LogBackupRetentionPeriod", this.LogBackupRetentionPeriod);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamSimple(map, prefix + "PlanType", this.PlanType);
            this.SetParamSimple(map, prefix + "BackupPeriodType", this.BackupPeriodType);
        }
    }
}

