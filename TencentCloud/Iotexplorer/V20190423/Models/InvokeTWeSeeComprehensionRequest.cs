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

namespace TencentCloud.Iotexplorer.V20190423.Models
{
    using System.Collections.Generic;

    public class InvokeTWeSeeComprehensionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>输入视频 / 图片的 URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputURL")]
        public string InputURL{ get; set; }

        /// <summary>
        /// <p>算法类型。可选值：</p><ul><li><code>VID_COMP</code>：视频理解</li><li><code>IMG_COMP</code>：图片理解</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceType")]
        public string ServiceType{ get; set; }

        /// <summary>
        /// <p>任务元数据</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metadata")]
        public SeeTaskMetadata Metadata{ get; set; }

        /// <summary>
        /// <p>视觉理解配置项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComprehensionConfig")]
        public SeeComprehensionConfig ComprehensionConfig{ get; set; }

        /// <summary>
        /// <p>等待结果的超时时间（单位：秒）。填 0 表示无需等待结果。最大超时时长 25 秒，默认超时时长 20 秒。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaitResultTimeout")]
        public long? WaitResultTimeout{ get; set; }

        /// <summary>
        /// <p>需额外等待结果的字段列表</p><p>枚举值：</p><ul><li>FaceRecognitionResult： 等待人脸检测结果（仅当 ComprehensionConfig.EnableFaceDetection = true 时有效）</li></ul><p>接口固定会等待视觉理解结果，可选增加等待人脸检测结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaitResultFields")]
        public string[] WaitResultFields{ get; set; }

        /// <summary>
        /// <p>回调目标 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackId")]
        public string CallbackId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InputURL", this.InputURL);
            this.SetParamSimple(map, prefix + "ServiceType", this.ServiceType);
            this.SetParamObj(map, prefix + "Metadata.", this.Metadata);
            this.SetParamObj(map, prefix + "ComprehensionConfig.", this.ComprehensionConfig);
            this.SetParamSimple(map, prefix + "WaitResultTimeout", this.WaitResultTimeout);
            this.SetParamArraySimple(map, prefix + "WaitResultFields.", this.WaitResultFields);
            this.SetParamSimple(map, prefix + "CallbackId", this.CallbackId);
        }
    }
}

