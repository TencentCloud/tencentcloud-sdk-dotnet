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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class MetricAllData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 索引流量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexTraffic")]
        public float? IndexTraffic{ get; set; }

        /// <summary>
        /// 存储大小
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public float? Storage{ get; set; }

        /// <summary>
        /// 读请求次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadReqTimes")]
        public long? ReadReqTimes{ get; set; }

        /// <summary>
        /// 写请求次数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WriteReqTimes")]
        public long? WriteReqTimes{ get; set; }

        /// <summary>
        /// 文档数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DocCount")]
        public long? DocCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IndexTraffic", this.IndexTraffic);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "ReadReqTimes", this.ReadReqTimes);
            this.SetParamSimple(map, prefix + "WriteReqTimes", this.WriteReqTimes);
            this.SetParamSimple(map, prefix + "DocCount", this.DocCount);
        }
    }
}

