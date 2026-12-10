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

    public class IndexSettingsField : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>索引主分片数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberOfShards")]
        public string NumberOfShards{ get; set; }

        /// <summary>
        /// <p>索引副本分片数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberOfReplicas")]
        public string NumberOfReplicas{ get; set; }

        /// <summary>
        /// <p>索引刷新频率</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RefreshInterval")]
        public string RefreshInterval{ get; set; }

        /// <summary>
        /// <p>动态字段识别开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dynamic")]
        public string Dynamic{ get; set; }

        /// <summary>
        /// <p>索引字段数上限</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalFieldsLimit")]
        public string TotalFieldsLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NumberOfShards", this.NumberOfShards);
            this.SetParamSimple(map, prefix + "NumberOfReplicas", this.NumberOfReplicas);
            this.SetParamSimple(map, prefix + "RefreshInterval", this.RefreshInterval);
            this.SetParamSimple(map, prefix + "Dynamic", this.Dynamic);
            this.SetParamSimple(map, prefix + "TotalFieldsLimit", this.TotalFieldsLimit);
        }
    }
}

