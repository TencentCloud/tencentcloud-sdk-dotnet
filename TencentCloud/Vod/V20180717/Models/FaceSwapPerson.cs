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

    public class FaceSwapPerson : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>源人脸数组。需输入该人物的全部参考图（同一个人的不同角度/表情）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcImages")]
        public string[] SrcImages{ get; set; }

        /// <summary>
        /// <p>目标人脸图。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DstImage")]
        public string DstImage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "SrcImages.", this.SrcImages);
            this.SetParamSimple(map, prefix + "DstImage", this.DstImage);
        }
    }
}

