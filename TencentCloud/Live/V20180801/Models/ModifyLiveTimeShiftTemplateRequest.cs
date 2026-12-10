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

    public class ModifyLiveTimeShiftTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 时移模板id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public ulong? TemplateId{ get; set; }

        /// <summary>
        /// 模板名称。
        /// 仅支持中文、英文、数字、_、-。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// 描述信息。
        /// 长度上限：1024字节。
        /// 仅支持中文、英文、数字、_、-。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 时移时长。
        /// 单位：s。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public ulong? Duration{ get; set; }

        /// <summary>
        /// 分片时长。
        /// 可取3-10。
        /// 单位：s。
        /// 默认值：5。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ItemDuration")]
        public ulong? ItemDuration{ get; set; }

        /// <summary>
        /// 是否去除水印。
        /// 传true则将录制原始流。
        /// 默认值：false。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoveWatermark")]
        public bool? RemoveWatermark{ get; set; }

        /// <summary>
        /// 转码流id列表。
        /// 此参数仅在 RemoveWatermark为false时生效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscodeTemplateIds")]
        public long?[] TranscodeTemplateIds{ get; set; }

        /// <summary>
        /// 地域。
        /// Mainland：中国大陆。
        /// Overseas：海外及港澳台地区。
        /// 默认值：Mainland。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "ItemDuration", this.ItemDuration);
            this.SetParamSimple(map, prefix + "RemoveWatermark", this.RemoveWatermark);
            this.SetParamArraySimple(map, prefix + "TranscodeTemplateIds.", this.TranscodeTemplateIds);
            this.SetParamSimple(map, prefix + "Area", this.Area);
        }
    }
}

