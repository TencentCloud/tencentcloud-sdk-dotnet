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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class SMTParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 数据处理KEY
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Key")]
        public string Key{ get; set; }

        /// <summary>
        /// 操作，DATE系统预设-时间戳，CUSTOMIZE自定义，MAPPING映射，JSONPATH
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operate")]
        public string Operate{ get; set; }

        /// <summary>
        /// 数据类型，ORIGINAL原始，STRING，INT64，FLOAT64，BOOLEAN，MAP，ARRAY
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SchemeType")]
        public string SchemeType{ get; set; }

        /// <summary>
        /// 数据处理VALUE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// VALUE处理
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueOperate")]
        public ValueParam ValueOperate{ get; set; }

        /// <summary>
        /// 原始VALUE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalValue")]
        public string OriginalValue{ get; set; }

        /// <summary>
        /// VALUE处理链
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ValueOperates")]
        public ValueParam[] ValueOperates{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Key", this.Key);
            this.SetParamSimple(map, prefix + "Operate", this.Operate);
            this.SetParamSimple(map, prefix + "SchemeType", this.SchemeType);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamObj(map, prefix + "ValueOperate.", this.ValueOperate);
            this.SetParamSimple(map, prefix + "OriginalValue", this.OriginalValue);
            this.SetParamArrayObj(map, prefix + "ValueOperates.", this.ValueOperates);
        }
    }
}

