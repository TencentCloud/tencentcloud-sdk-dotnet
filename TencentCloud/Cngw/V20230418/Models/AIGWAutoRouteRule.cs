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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWAutoRouteRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>目标模型服务 ID，必须属于该模型 API 的 ListModelServiceId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceId")]
        public string ModelServiceId{ get; set; }

        /// <summary>
        /// <p>内置意图代码，与 IntentId 二选一。</p><p>枚举值：</p><ul><li>Coder： 代码编写</li><li>Math： 数学计算</li><li>Translation： 翻译</li><li>Flash： 快速问答</li><li>Complex： 复杂推理</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentCode")]
        public string IntentCode{ get; set; }

        /// <summary>
        /// <p>自定义意图 ID，与 IntentCode 二选一。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentId")]
        public string IntentId{ get; set; }

        /// <summary>
        /// <p>意图展示名。仅查询返回，保存时忽略。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntentName")]
        public string IntentName{ get; set; }

        /// <summary>
        /// <p>目标模型服务名称。仅查询返回，保存时忽略。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelServiceName")]
        public string ModelServiceName{ get; set; }

        /// <summary>
        /// <p>目标服务当前的指定模型名。仅查询返回，保存时忽略。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>规则来源。不传时保存 Manual。枚举值：Recommend 智能推荐，Manual 手动添加。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Source")]
        public string Source{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ModelServiceId", this.ModelServiceId);
            this.SetParamSimple(map, prefix + "IntentCode", this.IntentCode);
            this.SetParamSimple(map, prefix + "IntentId", this.IntentId);
            this.SetParamSimple(map, prefix + "IntentName", this.IntentName);
            this.SetParamSimple(map, prefix + "ModelServiceName", this.ModelServiceName);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "Source", this.Source);
        }
    }
}

