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

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class CreateLiveRecordTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板名。仅支持中文、英文、数字、_、-。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>描述信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Flv录制参数，开启Flv录制时设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlvParam")]
        public RecordParam FlvParam{ get; set; }

        /// <summary>
        /// <p>Hls录制参数，开启hls录制时设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsParam")]
        public RecordParam HlsParam{ get; set; }

        /// <summary>
        /// <p>Mp4录制参数，开启Mp4录制时设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mp4Param")]
        public RecordParam Mp4Param{ get; set; }

        /// <summary>
        /// <p>Aac录制参数，开启Aac录制时设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AacParam")]
        public RecordParam AacParam{ get; set; }

        /// <summary>
        /// <p>直播类型，默认 0。<br>0：普通直播，<br>1：慢直播。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDelayLive")]
        public long? IsDelayLive{ get; set; }

        /// <summary>
        /// <p>HLS专属录制参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsSpecialParam")]
        public HlsSpecialParam HlsSpecialParam{ get; set; }

        /// <summary>
        /// <p>Mp3录制参数，开启Mp3录制时设置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mp3Param")]
        public RecordParam Mp3Param{ get; set; }

        /// <summary>
        /// <p>是否存储至 cos，值为 1 时表示存储至 cos。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CosStore")]
        public long? CosStore{ get; set; }

        /// <summary>
        /// <p>是否去除水印，类型为慢直播时此参数无效。<br>如果为false，则录制水印流或转码流；如果为true，则录制原始流。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveWatermark")]
        public bool? RemoveWatermark{ get; set; }

        /// <summary>
        /// <p>FLV 录制特殊参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlvSpecialParam")]
        public FlvSpecialParam FlvSpecialParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamObj(map, prefix + "FlvParam.", this.FlvParam);
            this.SetParamObj(map, prefix + "HlsParam.", this.HlsParam);
            this.SetParamObj(map, prefix + "Mp4Param.", this.Mp4Param);
            this.SetParamObj(map, prefix + "AacParam.", this.AacParam);
            this.SetParamSimple(map, prefix + "IsDelayLive", this.IsDelayLive);
            this.SetParamObj(map, prefix + "HlsSpecialParam.", this.HlsSpecialParam);
            this.SetParamObj(map, prefix + "Mp3Param.", this.Mp3Param);
            this.SetParamSimple(map, prefix + "CosStore", this.CosStore);
            this.SetParamSimple(map, prefix + "RemoveWatermark", this.RemoveWatermark);
            this.SetParamObj(map, prefix + "FlvSpecialParam.", this.FlvSpecialParam);
        }
    }
}

