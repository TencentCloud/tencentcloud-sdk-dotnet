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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class KBCapacity : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>最大字符数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCharSize")]
        public string MaxCharSize{ get; set; }

        /// <summary>
        /// <p>超量字符数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverCharSize")]
        public string OverCharSize{ get; set; }

        /// <summary>
        /// <p>已用字符数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsedCharSize")]
        public string UsedCharSize{ get; set; }

        /// <summary>
        /// <p>字符数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CharacterSize")]
        public CharacterSize CharacterSize{ get; set; }

        /// <summary>
        /// <p>容量</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ByteCapacity")]
        public ByteCapacity ByteCapacity{ get; set; }

        /// <summary>
        /// <p>知识库容量状态</p><p>枚举值：</p><ul><li>1： 正常</li><li>2： 超量但可用（pu 抵扣）</li><li>3： 超量不可用</li></ul>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CapacityStatus")]
        public long? CapacityStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MaxCharSize", this.MaxCharSize);
            this.SetParamSimple(map, prefix + "OverCharSize", this.OverCharSize);
            this.SetParamSimple(map, prefix + "UsedCharSize", this.UsedCharSize);
            this.SetParamObj(map, prefix + "CharacterSize.", this.CharacterSize);
            this.SetParamObj(map, prefix + "ByteCapacity.", this.ByteCapacity);
            this.SetParamSimple(map, prefix + "CapacityStatus", this.CapacityStatus);
        }
    }
}

