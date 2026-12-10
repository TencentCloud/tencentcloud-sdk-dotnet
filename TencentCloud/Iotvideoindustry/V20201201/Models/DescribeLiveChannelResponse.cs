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

namespace TencentCloud.Iotvideoindustry.V20201201.Models
{
    using System.Collections.Generic;

    public class DescribeLiveChannelResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 频道ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveChannelId")]
        public string LiveChannelId{ get; set; }

        /// <summary>
        /// 频道名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveChannelName")]
        public string LiveChannelName{ get; set; }

        /// <summary>
        /// 直播频道类型 1：固定直播；2：移动直播
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveChannelType")]
        public long? LiveChannelType{ get; set; }

        /// <summary>
        /// 通道直播状态：1: 未推流，2: 推流中
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveStatus")]
        public long? LiveStatus{ get; set; }

        /// <summary>
        /// 推流地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PushStreamAddress")]
        public string PushStreamAddress{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string[] CreateTime{ get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string[] UpdateTime{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LiveChannelId", this.LiveChannelId);
            this.SetParamSimple(map, prefix + "LiveChannelName", this.LiveChannelName);
            this.SetParamSimple(map, prefix + "LiveChannelType", this.LiveChannelType);
            this.SetParamSimple(map, prefix + "LiveStatus", this.LiveStatus);
            this.SetParamSimple(map, prefix + "PushStreamAddress", this.PushStreamAddress);
            this.SetParamArraySimple(map, prefix + "CreateTime.", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "UpdateTime.", this.UpdateTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

