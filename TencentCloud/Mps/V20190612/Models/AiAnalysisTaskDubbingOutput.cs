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

    public class AiAnalysisTaskDubbingOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>译制视频路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoPath")]
        public string VideoPath{ get; set; }

        /// <summary>
        /// <p>标记文件路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerPath")]
        public string SpeakerPath{ get; set; }

        /// <summary>
        /// <p>音色id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>译制视频存储位置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>额外结果，目前包含字幕文件结果 Url</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraOutput")]
        public string ExtraOutput{ get; set; }

        /// <summary>
        /// <p>译制视频FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoFileId")]
        public string VideoFileId{ get; set; }

        /// <summary>
        /// <p>标记文件FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerFileId")]
        public string SpeakerFileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VideoPath", this.VideoPath);
            this.SetParamSimple(map, prefix + "SpeakerPath", this.SpeakerPath);
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "ExtraOutput", this.ExtraOutput);
            this.SetParamSimple(map, prefix + "VideoFileId", this.VideoFileId);
            this.SetParamSimple(map, prefix + "SpeakerFileId", this.SpeakerFileId);
        }
    }
}

