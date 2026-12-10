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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class TrafficFlow : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实际流量，单位为 字节
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public ulong? Value{ get; set; }

        /// <summary>
        /// 格式化后的流量，单位见参数 FormatUnit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormatValue")]
        public float? FormatValue{ get; set; }

        /// <summary>
        /// 格式化后流量的单位
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FormatUnit")]
        public string FormatUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "FormatValue", this.FormatValue);
            this.SetParamSimple(map, prefix + "FormatUnit", this.FormatUnit);
        }
    }
}

