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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class AutoSnapshotPolicyInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 快照策略ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoSnapshotPolicyId")]
        public string AutoSnapshotPolicyId{ get; set; }

        /// <summary>
        /// 快照策略名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// 快照策略创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreationTime")]
        public string CreationTime{ get; set; }

        /// <summary>
        /// 关联的文件系统个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystemNums")]
        public ulong? FileSystemNums{ get; set; }

        /// <summary>
        /// 快照定期备份在一星期哪一天，该参数与DayOfMonth,IntervalDays互斥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string DayOfWeek{ get; set; }

        /// <summary>
        /// 快照定期备份在一天的哪一小时
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public string Hour{ get; set; }

        /// <summary>
        /// 是否激活定期快照功能,1代表已激活，0代表未激活
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsActivated")]
        public ulong? IsActivated{ get; set; }

        /// <summary>
        /// 下一次触发快照时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextActiveTime")]
        public string NextActiveTime{ get; set; }

        /// <summary>
        /// 快照策略状态，available代表快照策略状态正常。这里只有一种状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 账号ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// 保留时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliveDays")]
        public ulong? AliveDays{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 文件系统信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileSystems")]
        public FileSystemByPolicy[] FileSystems{ get; set; }

        /// <summary>
        /// 快照定期备份在一个月的某个时间；该参数与DayOfWeek,IntervalDays互斥
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public string DayOfMonth{ get; set; }

        /// <summary>
        /// 快照定期间隔天数，1-365 天；该参数与DayOfMonth,DayOfWeek互斥
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalDays")]
        public ulong? IntervalDays{ get; set; }

        /// <summary>
        /// 跨地域复制的快照保留时间，单位天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossRegionsAliveDays")]
        public ulong? CrossRegionsAliveDays{ get; set; }

        /// <summary>
        /// 快照策略标签
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagInfo[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoSnapshotPolicyId", this.AutoSnapshotPolicyId);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "CreationTime", this.CreationTime);
            this.SetParamSimple(map, prefix + "FileSystemNums", this.FileSystemNums);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
            this.SetParamSimple(map, prefix + "IsActivated", this.IsActivated);
            this.SetParamSimple(map, prefix + "NextActiveTime", this.NextActiveTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "AliveDays", this.AliveDays);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamArrayObj(map, prefix + "FileSystems.", this.FileSystems);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "IntervalDays", this.IntervalDays);
            this.SetParamSimple(map, prefix + "CrossRegionsAliveDays", this.CrossRegionsAliveDays);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

