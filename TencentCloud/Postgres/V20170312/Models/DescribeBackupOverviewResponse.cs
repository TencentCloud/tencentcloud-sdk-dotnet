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

    public class DescribeBackupOverviewResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 总免费空间大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalFreeSize")]
        public ulong? TotalFreeSize{ get; set; }

        /// <summary>
        /// 已使用免费空间大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedFreeSize")]
        public ulong? UsedFreeSize{ get; set; }

        /// <summary>
        /// 已使用收费空间大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedBillingSize")]
        public ulong? UsedBillingSize{ get; set; }

        /// <summary>
        /// 日志备份数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogBackupCount")]
        public ulong? LogBackupCount{ get; set; }

        /// <summary>
        /// 日志备份大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogBackupSize")]
        public ulong? LogBackupSize{ get; set; }

        /// <summary>
        /// 手动创建的基础备份数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManualBaseBackupCount")]
        public ulong? ManualBaseBackupCount{ get; set; }

        /// <summary>
        /// 手动创建的基础备份大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManualBaseBackupSize")]
        public ulong? ManualBaseBackupSize{ get; set; }

        /// <summary>
        /// 自动创建的基础备份数量。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoBaseBackupCount")]
        public ulong? AutoBaseBackupCount{ get; set; }

        /// <summary>
        /// 自动创建的基础备份大小，单位byte。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoBaseBackupSize")]
        public ulong? AutoBaseBackupSize{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalFreeSize", this.TotalFreeSize);
            this.SetParamSimple(map, prefix + "UsedFreeSize", this.UsedFreeSize);
            this.SetParamSimple(map, prefix + "UsedBillingSize", this.UsedBillingSize);
            this.SetParamSimple(map, prefix + "LogBackupCount", this.LogBackupCount);
            this.SetParamSimple(map, prefix + "LogBackupSize", this.LogBackupSize);
            this.SetParamSimple(map, prefix + "ManualBaseBackupCount", this.ManualBaseBackupCount);
            this.SetParamSimple(map, prefix + "ManualBaseBackupSize", this.ManualBaseBackupSize);
            this.SetParamSimple(map, prefix + "AutoBaseBackupCount", this.AutoBaseBackupCount);
            this.SetParamSimple(map, prefix + "AutoBaseBackupSize", this.AutoBaseBackupSize);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

