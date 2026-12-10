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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CosBucketBillingInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public ulong? AppId{ get; set; }

        /// <summary>
        /// <p>uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerUin")]
        public string OwnerUin{ get; set; }

        /// <summary>
        /// <p>昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerNickName")]
        public string OwnerNickName{ get; set; }

        /// <summary>
        /// <p>存储桶数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketCount")]
        public ulong? BucketCount{ get; set; }

        /// <summary>
        /// <p>0 未购买 1  已单独购买 2 已被共享</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BuyStatus")]
        public ulong? BuyStatus{ get; set; }

        /// <summary>
        /// <p>共享账号appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppId")]
        public ulong? ShareFromAppId{ get; set; }

        /// <summary>
        /// <p>共享账号uin</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromUin")]
        public string ShareFromUin{ get; set; }

        /// <summary>
        /// <p>共享账号昵称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromNickName")]
        public string ShareFromNickName{ get; set; }

        /// <summary>
        /// <p>监控的存储桶数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorBucketCount")]
        public ulong? MonitorBucketCount{ get; set; }

        /// <summary>
        /// <p>0 关闭 1 开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoMonitor")]
        public ulong? IsAutoMonitor{ get; set; }

        /// <summary>
        /// <p>是否启用白名单日志功能</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogFeatureWhitelist")]
        public bool? LogFeatureWhitelist{ get; set; }

        /// <summary>
        /// <p>是否存在新的后付费订单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHaveNewPostOrder")]
        public bool? IsHaveNewPostOrder{ get; set; }

        /// <summary>
        /// <p>是否存在旧后付费订单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHaveOldPostOrder")]
        public bool? IsHaveOldPostOrder{ get; set; }

        /// <summary>
        /// <p>后付费产品列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostProductList")]
        public long?[] PostProductList{ get; set; }

        /// <summary>
        /// <p>该 AppId 新增桶默认采样率，单位为 0～1 比率</p><p>取值范围：[0.001, 1]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultSampleRate")]
        public float? DefaultSampleRate{ get; set; }

        /// <summary>
        /// <p>是否白名单，仅用于控制前端范围和精度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketSamplingRateWhitelist")]
        public bool? BucketSamplingRateWhitelist{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "OwnerUin", this.OwnerUin);
            this.SetParamSimple(map, prefix + "OwnerNickName", this.OwnerNickName);
            this.SetParamSimple(map, prefix + "BucketCount", this.BucketCount);
            this.SetParamSimple(map, prefix + "BuyStatus", this.BuyStatus);
            this.SetParamSimple(map, prefix + "ShareFromAppId", this.ShareFromAppId);
            this.SetParamSimple(map, prefix + "ShareFromUin", this.ShareFromUin);
            this.SetParamSimple(map, prefix + "ShareFromNickName", this.ShareFromNickName);
            this.SetParamSimple(map, prefix + "MonitorBucketCount", this.MonitorBucketCount);
            this.SetParamSimple(map, prefix + "IsAutoMonitor", this.IsAutoMonitor);
            this.SetParamSimple(map, prefix + "LogFeatureWhitelist", this.LogFeatureWhitelist);
            this.SetParamSimple(map, prefix + "IsHaveNewPostOrder", this.IsHaveNewPostOrder);
            this.SetParamSimple(map, prefix + "IsHaveOldPostOrder", this.IsHaveOldPostOrder);
            this.SetParamArraySimple(map, prefix + "PostProductList.", this.PostProductList);
            this.SetParamSimple(map, prefix + "DefaultSampleRate", this.DefaultSampleRate);
            this.SetParamSimple(map, prefix + "BucketSamplingRateWhitelist", this.BucketSamplingRateWhitelist);
        }
    }
}

