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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class DescribeTelCdrRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>起始时间戳，Unix 秒级时间戳，最大支持近180天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeStamp")]
        public long? StartTimeStamp{ get; set; }

        /// <summary>
        /// <p>结束时间戳，Unix 秒级时间戳，结束时间与开始时间的区间范围小于90天。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeStamp")]
        public long? EndTimeStamp{ get; set; }

        /// <summary>
        /// <p>应用 ID（必填），可以查看 https://console.cloud.tencent.com/ccc</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// <p>分页尺寸（必填），上限 100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public long? PageSize{ get; set; }

        /// <summary>
        /// <p>分页页码（必填），从 0 开始</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNumber")]
        public long? PageNumber{ get; set; }

        /// <summary>
        /// <p>实例 ID（废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        [System.Obsolete]
        public long? InstanceId{ get; set; }

        /// <summary>
        /// <p>返回数据条数，上限（废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        [System.Obsolete]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>偏移（废弃）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        [System.Obsolete]
        public long? Offset{ get; set; }

        /// <summary>
        /// <p>按手机号筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Phones")]
        public string[] Phones{ get; set; }

        /// <summary>
        /// <p>按SessionId筛选</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionIds")]
        public string[] SessionIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTimeStamp", this.StartTimeStamp);
            this.SetParamSimple(map, prefix + "EndTimeStamp", this.EndTimeStamp);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNumber", this.PageNumber);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamArraySimple(map, prefix + "Phones.", this.Phones);
            this.SetParamArraySimple(map, prefix + "SessionIds.", this.SessionIds);
        }
    }
}

