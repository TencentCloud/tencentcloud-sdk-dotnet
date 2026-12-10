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

    public class CloneViralContent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>自定义提示词，对生成视频的要求。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserPrompt")]
        public string UserPrompt{ get; set; }

        /// <summary>
        /// <p>生成视频的目标语言。</p><p>枚举值：</p><ul><li>zh： 中文。</li><li>en： 英文。</li><li>ja： 日文。</li><li>ko： 韩文。</li><li>es： 西班牙文。</li><li>pt： 葡萄牙文。</li><li>instrumental： 纯音乐无口播。</li></ul><p>默认值：不指定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Language")]
        public string Language{ get; set; }

        /// <summary>
        /// <p>目标市场。</p><p>枚举值：</p><ul><li>north_america： 北美。</li><li>europe： 欧洲。</li><li>china： 中国。</li><li>japan： 日本。</li><li>korea： 韩国。</li><li>sea： 东南亚。</li><li>brazil： 巴西。</li></ul><p>默认值：不指定。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Market")]
        public string Market{ get; set; }

        /// <summary>
        /// <p>裂变程度。</p><p>枚举值：</p><ul><li>exact： 精准1:1复刻。</li><li>low： 低。</li><li>medium： 中等。</li><li>high： 高。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FissionLevel")]
        public string FissionLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "UserPrompt", this.UserPrompt);
            this.SetParamSimple(map, prefix + "Language", this.Language);
            this.SetParamSimple(map, prefix + "Market", this.Market);
            this.SetParamSimple(map, prefix + "FissionLevel", this.FissionLevel);
        }
    }
}

