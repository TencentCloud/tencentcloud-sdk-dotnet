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

namespace TencentCloud.Apm.V20210622.Models
{
    using System.Collections.Generic;

    public class CreateApmInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 业务系统名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 业务系统描述信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Trace 数据保存时长（单位：天，默认存储时长为3天）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TraceDuration")]
        public long? TraceDuration{ get; set; }

        /// <summary>
        /// 业务系统 Tag 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public ApmTag[] Tags{ get; set; }

        /// <summary>
        /// 业务系统上报额度值，默认赋值为0表示不限制上报额度，已废弃
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpanDailyCounters")]
        [System.Obsolete]
        public ulong? SpanDailyCounters{ get; set; }

        /// <summary>
        /// 业务系统的计费模式（0=按量付费，1=预付费）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public long? PayMode{ get; set; }

        /// <summary>
        /// 是否为免费版业务系统（0=付费版；1=TSF 受限免费版；2=免费版）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Free")]
        public long? Free{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "TraceDuration", this.TraceDuration);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "SpanDailyCounters", this.SpanDailyCounters);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "Free", this.Free);
        }
    }
}

