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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class InvokeVideosKeywordsAnalyzerRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 产品ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductId")]
        public string ProductId{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceName")]
        public string DeviceName{ get; set; }

        /// <summary>
        /// 开始时间。
        /// 
        /// 注：
        /// 1. 单位为毫秒（ms）
        /// 2. 时间区间必须控制在某一个自然天内，不支持跨天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeMs")]
        public long? StartTimeMs{ get; set; }

        /// <summary>
        /// 结束时间。
        /// 
        /// 注：
        /// 1. 单位为毫秒（ms）
        /// 2. 时间区间必须控制在某一个自然天内，不支持跨天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeMs")]
        public long? EndTimeMs{ get; set; }

        /// <summary>
        /// 返回的关键词的最大数量，默认为5；最大不能超过10
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeywordsMaxNum")]
        public ulong? KeywordsMaxNum{ get; set; }

        /// <summary>
        /// 返回的关键词的语言类型，支持的类型有：en-US、zh-CN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeywordsLang")]
        public string KeywordsLang{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProductId", this.ProductId);
            this.SetParamSimple(map, prefix + "DeviceName", this.DeviceName);
            this.SetParamSimple(map, prefix + "StartTimeMs", this.StartTimeMs);
            this.SetParamSimple(map, prefix + "EndTimeMs", this.EndTimeMs);
            this.SetParamSimple(map, prefix + "KeywordsMaxNum", this.KeywordsMaxNum);
            this.SetParamSimple(map, prefix + "KeywordsLang", this.KeywordsLang);
        }
    }
}

