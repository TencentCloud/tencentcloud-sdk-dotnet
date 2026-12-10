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

namespace TencentCloud.Gme.V20180711.Models
{
    using System.Collections.Generic;

    public class SceneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 'RealTime','实时语音分析',
        /// 'VoiceMessage','语音消息',
        /// 'GMECloudApi':'GME云API接口'
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneId")]
        public string SceneId{ get; set; }

        /// <summary>
        /// 开关状态，true开启/false关闭
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public bool? Status{ get; set; }

        /// <summary>
        /// 用户回调地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallbackUrl")]
        public string CallbackUrl{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SceneId", this.SceneId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CallbackUrl", this.CallbackUrl);
        }
    }
}

