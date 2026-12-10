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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class AdjustmentInferenceResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 推理状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 推理错误信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Error")]
        public string Error{ get; set; }

        /// <summary>
        /// 待评测模型的回答，JSON字符串列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Responses")]
        public string[] Responses{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Error", this.Error);
            this.SetParamArraySimple(map, prefix + "Responses.", this.Responses);
        }
    }
}

