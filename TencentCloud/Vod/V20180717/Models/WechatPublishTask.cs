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

    public class WechatPublishTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 任务 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// 任务状态，取值：
        /// WAITING：等待中；
        /// PROCESSING：处理中；
        /// FINISH：已完成。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 错误码
        /// <li>0：成功；</li>
        /// <li>其他值：失败。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public long? ErrCode{ get; set; }

        /// <summary>
        /// 错误信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 发布视频文件 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// 微信发布模板 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public ulong? Definition{ get; set; }

        /// <summary>
        /// 发布视频所对应的转码模板 ID，为 0 代表原始视频。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceDefinition")]
        public ulong? SourceDefinition{ get; set; }

        /// <summary>
        /// 微信发布状态，取值：
        /// <li>FAIL：失败；</li>
        /// <li>SUCCESS：成功；</li>
        /// <li>AUDITNOTPASS：审核未通过；</li>
        /// <li>NOTTRIGGERED：尚未发起微信发布。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatStatus")]
        public string WechatStatus{ get; set; }

        /// <summary>
        /// 微信 Vid。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatVid")]
        public string WechatVid{ get; set; }

        /// <summary>
        /// 微信地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WechatUrl")]
        public string WechatUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamSimple(map, prefix + "SourceDefinition", this.SourceDefinition);
            this.SetParamSimple(map, prefix + "WechatStatus", this.WechatStatus);
            this.SetParamSimple(map, prefix + "WechatVid", this.WechatVid);
            this.SetParamSimple(map, prefix + "WechatUrl", this.WechatUrl);
        }
    }
}

