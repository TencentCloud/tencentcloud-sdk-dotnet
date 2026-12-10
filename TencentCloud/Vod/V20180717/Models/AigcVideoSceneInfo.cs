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
    using System.Collections.Generic;

    public class AigcVideoSceneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>AIGC 生视频场景类型。</p><p>枚举值：</p><ul><li>product_showcase：  产品360度展示。</li><li>character_scene： 角色场景。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>产品展示参数配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductShowcaseConfig")]
        public ProductShowcaseConfig ProductShowcaseConfig{ get; set; }

        /// <summary>
        /// <p>角色场景参数配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CharacterSceneConfig")]
        public CharacterSceneConfig CharacterSceneConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "ProductShowcaseConfig.", this.ProductShowcaseConfig);
            this.SetParamObj(map, prefix + "CharacterSceneConfig.", this.CharacterSceneConfig);
        }
    }
}

