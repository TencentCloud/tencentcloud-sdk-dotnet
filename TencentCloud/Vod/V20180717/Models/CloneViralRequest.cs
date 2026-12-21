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

    public class CloneViralRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p><b>点播<a href="/document/product/266/14574">应用</a> ID。从2023年12月25日起开通点播的客户，如访问点播应用中的资源（无论是默认应用还是新创建的应用），必须将该字段填写为应用 ID。</b></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// <p>参考视频，有且只能有一个。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public CloneViralInputFileInfo[] FileInfos{ get; set; }

        /// <summary>
        /// <p>生成模式。</p><p>枚举值：</p><ul><li>script： 脚本级爆款复刻。</li><li>motion： 动作级爆款复刻。</li></ul><p>默认值：script</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>产品信息。当生成模式 为 script 和 motion 时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public CloneViralProduct Product{ get; set; }

        /// <summary>
        /// <p>内容/风格相关参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public CloneViralContent Content{ get; set; }

        /// <summary>
        /// <p>模特形象相关参数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Persona")]
        public CloneViralPersona Persona{ get; set; }

        /// <summary>
        /// <p>其他参考素材（如背景、服装）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reference")]
        public CloneViralReference Reference{ get; set; }

        /// <summary>
        /// <p>输出配置信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputConfig")]
        public CloneViralOutputConfig OutputConfig{ get; set; }

        /// <summary>
        /// <p>用于去重的识别码，如果三天内曾有过相同的识别码的请求，则本次的请求会返回错误。最长 50 个字符，不带或者带空字符串表示不做去重。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>来源上下文，用于透传用户请求信息，音画质重生完成回调将返回该字段值，最长 1000 个字符。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionContext")]
        public string SessionContext{ get; set; }

        /// <summary>
        /// <p>任务的优先级，数值越大优先级越高，取值范围是 -10 到 10，不填代表 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TasksPriority")]
        public long? TasksPriority{ get; set; }

        /// <summary>
        /// <p>保留字段，特殊用途时使用。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtInfo")]
        public string ExtInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamObj(map, prefix + "Product.", this.Product);
            this.SetParamObj(map, prefix + "Content.", this.Content);
            this.SetParamObj(map, prefix + "Persona.", this.Persona);
            this.SetParamObj(map, prefix + "Reference.", this.Reference);
            this.SetParamObj(map, prefix + "OutputConfig.", this.OutputConfig);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SessionContext", this.SessionContext);
            this.SetParamSimple(map, prefix + "TasksPriority", this.TasksPriority);
            this.SetParamSimple(map, prefix + "ExtInfo", this.ExtInfo);
        }
    }
}

