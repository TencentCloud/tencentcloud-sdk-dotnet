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

    public class CloneViralPersona : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模特性别</p><p>枚举值：</p><ul><li>male： 男性。</li><li>female： 女性。</li><li>any： 任何性别。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gender")]
        public string Gender{ get; set; }

        /// <summary>
        /// <p>年龄段。</p><p>枚举值：</p><ul><li>teenager： 少年。</li><li>youth： 青年。</li><li>middle_aged： 中年。</li><li>senior： 老年。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Age")]
        public string Age{ get; set; }

        /// <summary>
        /// <p>外观特征。</p><p>枚举值：</p><ul><li>caucasian： 高加索。</li><li>asian： 亚裔。</li><li>latino： 拉丁。</li><li>african： 非裔。</li><li>middle_eastern： 中东。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ethnicity")]
        public string Ethnicity{ get; set; }

        /// <summary>
        /// <p>体型。</p><p>枚举值：</p><ul><li>slim： 苗条。</li><li>standard： 标准。</li><li>athletic： 运动型。</li><li>chubby： 圆润。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BodyType")]
        public string BodyType{ get; set; }

        /// <summary>
        /// <p>人物图片文件信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public CloneViralInputFileInfo[] Images{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Gender", this.Gender);
            this.SetParamSimple(map, prefix + "Age", this.Age);
            this.SetParamSimple(map, prefix + "Ethnicity", this.Ethnicity);
            this.SetParamSimple(map, prefix + "BodyType", this.BodyType);
            this.SetParamArrayObj(map, prefix + "Images.", this.Images);
        }
    }
}

