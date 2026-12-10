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

    public class DescribeLiveDomainsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名状态过滤。0-停用，1-启用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainStatus")]
        public ulong? DomainStatus{ get; set; }

        /// <summary>
        /// 域名类型过滤。0-推流，1-播放。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainType")]
        public ulong? DomainType{ get; set; }

        /// <summary>
        /// 分页大小，范围：10~100。默认10。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageSize")]
        public ulong? PageSize{ get; set; }

        /// <summary>
        /// 取第几页，范围：1~100000。默认1。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PageNum")]
        public ulong? PageNum{ get; set; }

        /// <summary>
        /// 0 普通直播 1慢直播 默认0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDelayLive")]
        public ulong? IsDelayLive{ get; set; }

        /// <summary>
        /// 域名前缀。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainPrefix")]
        public string DomainPrefix{ get; set; }

        /// <summary>
        /// 播放区域，只在 DomainType=1 时该参数有意义。
        /// 1: 国内。
        /// 2: 全球。
        /// 3: 海外。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlayType")]
        public ulong? PlayType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DomainStatus", this.DomainStatus);
            this.SetParamSimple(map, prefix + "DomainType", this.DomainType);
            this.SetParamSimple(map, prefix + "PageSize", this.PageSize);
            this.SetParamSimple(map, prefix + "PageNum", this.PageNum);
            this.SetParamSimple(map, prefix + "IsDelayLive", this.IsDelayLive);
            this.SetParamSimple(map, prefix + "DomainPrefix", this.DomainPrefix);
            this.SetParamSimple(map, prefix + "PlayType", this.PlayType);
        }
    }
}

