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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribePGRealtimeSettingsResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否挂起。<b>全局生效</b>(所有节点):设为 true 时立即断开该全部在线 WebSocket 连接,拒绝新连接(HTTP 403 <code>Realtime was disabled for this tenant</code>),并禁用服务端广播 API。设为 false 恢复。任何 suspend 值的变化都会触发一次断连(客户端需重连)。</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suspend")]
        public bool? Suspend{ get; set; }

        /// <summary>
        /// <p>仅允许 private 频道。设为 true 后,客户端无法 join 带 <code>public:</code> 前缀的频道(全部走 <code>private:</code> 前缀 + RLS 鉴权)。</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateOnly")]
        public bool? PrivateOnly{ get; set; }

        /// <summary>
        /// <p>presence 总开关。设为 false 时客户端对频道的 presence join 请求被拒绝。</p><p>默认值：false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PresenceEnabled")]
        public bool? PresenceEnabled{ get; set; }

        /// <summary>
        /// <p>最大并发用户数(按用户统计,同一用户多连接合并计数)。超限时新连接被拒。压测/生产口径可调(如 50000)。</p><p>默认值：200</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrentUsers")]
        public long? MaxConcurrentUsers{ get; set; }

        /// <summary>
        /// <p>每秒最大事件数(所有客户端 broadcast 事件计数总和)。超限返回 <code>RealtimeSubscribeConflictError</code> / 429 限流。</p><p>默认值：100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxEventsPerSecond")]
        public long? MaxEventsPerSecond{ get; set; }

        /// <summary>
        /// <p>每秒最大 join 数。超限新 join 被限流。容量口径:按重连风暴规模预留(如 40000 在线 / 30s 重连 ≈ 1300/s,配 3000 = 2 倍余量)。</p><p>默认值：100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxJoinsPerSecond")]
        public long? MaxJoinsPerSecond{ get; set; }

        /// <summary>
        /// <p>每秒最大消息字节数(所有广播负载流量)。超限消息被拒。</p><p>默认值：100000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxBytesPerSecond")]
        public long? MaxBytesPerSecond{ get; set; }

        /// <summary>
        /// <p>单客户端最大频道数。超限时该客户端无法 join 更多频道。</p><p>默认值：100</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxChannelsPerClient")]
        public long? MaxChannelsPerClient{ get; set; }

        /// <summary>
        /// <p>每秒最大 presence 事件数(所有客户端 track/untrack 计数总和)。超限 presence 变更被拒。</p><p>默认值：1000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxPresenceEventsPerSecond")]
        public long? MaxPresenceEventsPerSecond{ get; set; }

        /// <summary>
        /// <p>单条消息最大负载(KB)。超限消息被拒。</p><p>默认值：3000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxPayloadSizeInKB")]
        public long? MaxPayloadSizeInKB{ get; set; }

        /// <summary>
        /// <p>数据库连接池大小(供 RLS 鉴权查询使用)。每个客户端 join 需从池中借用一个连接执行鉴权查询,池满时 join 排队(表现为 join 延迟上升)。</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionPool")]
        public long? ConnectionPool{ get; set; }

        /// <summary>
        /// <p>CDC(postgres_changes)专用数据库连接池大小,与广播/鉴权池隔离。影响 postgres_changes 订阅的读写与轮询吞吐。</p><p>默认值：1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PostgresChangesPool")]
        public long? PostgresChangesPool{ get; set; }

        /// <summary>
        /// <p>编辑更新时间</p><p>参数格式：ISO8601 格式，格式 格式  YYYY-MM-DDTHH:mm:ssZ</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedTime")]
        public string UpdatedTime{ get; set; }

        /// <summary>
        /// <p>创建时间</p><p>参数格式：ISO8601 格式，格式 格式  YYYY-MM-DDTHH:mm:ssZ</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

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
            this.SetParamSimple(map, prefix + "Suspend", this.Suspend);
            this.SetParamSimple(map, prefix + "PrivateOnly", this.PrivateOnly);
            this.SetParamSimple(map, prefix + "PresenceEnabled", this.PresenceEnabled);
            this.SetParamSimple(map, prefix + "MaxConcurrentUsers", this.MaxConcurrentUsers);
            this.SetParamSimple(map, prefix + "MaxEventsPerSecond", this.MaxEventsPerSecond);
            this.SetParamSimple(map, prefix + "MaxJoinsPerSecond", this.MaxJoinsPerSecond);
            this.SetParamSimple(map, prefix + "MaxBytesPerSecond", this.MaxBytesPerSecond);
            this.SetParamSimple(map, prefix + "MaxChannelsPerClient", this.MaxChannelsPerClient);
            this.SetParamSimple(map, prefix + "MaxPresenceEventsPerSecond", this.MaxPresenceEventsPerSecond);
            this.SetParamSimple(map, prefix + "MaxPayloadSizeInKB", this.MaxPayloadSizeInKB);
            this.SetParamSimple(map, prefix + "ConnectionPool", this.ConnectionPool);
            this.SetParamSimple(map, prefix + "PostgresChangesPool", this.PostgresChangesPool);
            this.SetParamSimple(map, prefix + "UpdatedTime", this.UpdatedTime);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

