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

    public class KVParam : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 分隔符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Delimiter")]
        public string Delimiter{ get; set; }

        /// <summary>
        /// key-value二次解析分隔符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Regex")]
        public string Regex{ get; set; }

        /// <summary>
        /// 保留源Key，默认为false不保留
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeepOriginalKey")]
        public string KeepOriginalKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Delimiter", this.Delimiter);
            this.SetParamSimple(map, prefix + "Regex", this.Regex);
            this.SetParamSimple(map, prefix + "KeepOriginalKey", this.KeepOriginalKey);
        }
    }
}

