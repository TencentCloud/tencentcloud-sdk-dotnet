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

namespace TencentCloud.Vod.V20180717.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class ProcessImageAsyncInputExtendedParameter : AbstractModel
    {
        
        /// <summary>
        /// <p>输入模型的提示词。</p>
        /// </summary>
        [JsonProperty("Prompts")]
        public string[] Prompts{ get; set; }

        /// <summary>
        /// <p>擦除蒙版。白色区域擦除，黑色区域保留。<br>仅在通用物体人物擦除模板中有效。</p>
        /// </summary>
        [JsonProperty("MaskInfo")]
        public ImageMaskInfo MaskInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Prompts.", this.Prompts);
            this.SetParamObj(map, prefix + "MaskInfo.", this.MaskInfo);
        }
    }
}

