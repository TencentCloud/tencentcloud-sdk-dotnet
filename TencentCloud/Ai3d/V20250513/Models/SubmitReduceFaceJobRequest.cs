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

namespace TencentCloud.Ai3d.V20250513.Models
{
    using System.Collections.Generic;

    public class SubmitReduceFaceJobRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>源3D模型文件。其中参数 Type 和 Url 必填，参数 PreviewImageUrl 无意义，可忽略。Type可选值：OBJ，GLB，FBX</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("File3D")]
        public File3D File3D{ get; set; }

        /// <summary>
        /// <p>多边形类型，表示模型的表面由几边形网格构成，默认为triangle,参考值:<br>triangle:三角形面。<br>quadrilateral：四边形面。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolygonType")]
        public string PolygonType{ get; set; }

        /// <summary>
        /// <p>减面后面数档位类型，可选值：high，medium, low。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceLevel")]
        public string FaceLevel{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "File3D.", this.File3D);
            this.SetParamSimple(map, prefix + "PolygonType", this.PolygonType);
            this.SetParamSimple(map, prefix + "FaceLevel", this.FaceLevel);
        }
    }
}

