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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class GetFaceIdResultRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>SDK人脸核身流程的标识。</p><ul><li>调用<a href="https://cloud.tencent.com/document/product/1007/49198">GetFaceIdToken</a>接口时生成。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceIdToken")]
        public string FaceIdToken{ get; set; }

        /// <summary>
        /// <p>是否需要拉取视频。</p><ul><li>默认false：不需要。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNeedVideo")]
        public bool? IsNeedVideo{ get; set; }

        /// <summary>
        /// <p>是否需要拉取截帧。</p><ul><li>默认false：不需要。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNeedBestFrame")]
        public bool? IsNeedBestFrame{ get; set; }

        /// <summary>
        /// <p>是否对回包整体进行加密。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEncryptResponse")]
        public bool? IsEncryptResponse{ get; set; }

        /// <summary>
        /// <p>是否需要对返回中的敏感信息进行加密。<br>只需指定加密算法Algorithm即可，其余字段传入默认值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Encryption")]
        public Encryption Encryption{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FaceIdToken", this.FaceIdToken);
            this.SetParamSimple(map, prefix + "IsNeedVideo", this.IsNeedVideo);
            this.SetParamSimple(map, prefix + "IsNeedBestFrame", this.IsNeedBestFrame);
            this.SetParamSimple(map, prefix + "IsEncryptResponse", this.IsEncryptResponse);
            this.SetParamObj(map, prefix + "Encryption.", this.Encryption);
        }
    }
}

