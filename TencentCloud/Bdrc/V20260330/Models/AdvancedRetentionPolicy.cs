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

namespace TencentCloud.Bdrc.V20260330.Models
{
    using System.Collections.Generic;

    public class AdvancedRetentionPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 保留设定天数中的每天最新的一个备份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Days")]
        public ulong? Days{ get; set; }

        /// <summary>
        /// 保留设置周中的每周最新的一个备份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Weeks")]
        public ulong? Weeks{ get; set; }

        /// <summary>
        /// 保留设置月内的每月最新的一个备份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Months")]
        public ulong? Months{ get; set; }

        /// <summary>
        /// 保留设置年内的每年最新的一个备份
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Years")]
        public ulong? Years{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Days", this.Days);
            this.SetParamSimple(map, prefix + "Weeks", this.Weeks);
            this.SetParamSimple(map, prefix + "Months", this.Months);
            this.SetParamSimple(map, prefix + "Years", this.Years);
        }
    }
}

