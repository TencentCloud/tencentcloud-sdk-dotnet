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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class ImageEraseObjectConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>能力配置开关，可选值：</p><p>ON：开启；<br>OFF：关闭。<br>默认值：ON。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>涂抹擦除的mask文件输入信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaskInfo")]
        public MediaInputInfo MaskInfo{ get; set; }

        /// <summary>
        /// <p>不同擦除能力的模型档位，可选值：</p><p>枚举值：</p><p>erase-lite： 偏向擦除速度和性价比<br>erase-flash： 偏向擦除效果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }

        /// <summary>
        /// <p>当需要进行场景化自动擦除，设定需要擦除的对象。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErasePrompt")]
        public string ErasePrompt{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamObj(map, prefix + "MaskInfo.", this.MaskInfo);
            this.SetParamSimple(map, prefix + "Model", this.Model);
            this.SetParamSimple(map, prefix + "ErasePrompt", this.ErasePrompt);
        }
    }
}

