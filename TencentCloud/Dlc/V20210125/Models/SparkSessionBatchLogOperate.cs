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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class SparkSessionBatchLogOperate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 操作提示
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Text")]
        public string Text{ get; set; }

        /// <summary>
        /// 操作类型：COPY、LOG、UI、RESULT、List、TAB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operate")]
        public string Operate{ get; set; }

        /// <summary>
        /// 补充信息：如：taskid、sessionid、sparkui等
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Supplement")]
        public KVPair[] Supplement{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Text", this.Text);
            this.SetParamSimple(map, prefix + "Operate", this.Operate);
            this.SetParamArrayObj(map, prefix + "Supplement.", this.Supplement);
        }
    }
}

